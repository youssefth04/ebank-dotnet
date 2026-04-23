using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;

namespace ebank.services.impl
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ChatService(IChatRepository chatRepository, IEmployeeRepository employeeRepository)
        {
            _chatRepository = chatRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(string userId)
        {
            var conversations = await _chatRepository.GetUserConversationsAsync(userId);
            var result = new List<ConversationDto>();

            foreach (var conv in conversations)
            {
                var otherUserId = conv.CreatedBy == userId ? conv.ParticipantId : conv.CreatedBy;
                var isOnline = await _chatRepository.IsUserOnlineAsync(otherUserId);

                result.Add(new ConversationDto
                {
                    Id = conv.Id,
                    ParticipantId = otherUserId,
                    ParticipantName = conv.ParticipantName,
                    ParticipantAvatar = conv.ParticipantAvatar,
                    LastMessage = conv.LastMessage,
                    LastMessageAt = conv.LastMessageAt,
                    UnreadCount = conv.UnreadCount,
                    IsOnline = isOnline
                });
            }

            return result.OrderByDescending(c => c.LastMessageAt);
        }

        public async Task<ConversationDto> GetOrCreateConversationAsync(string currentUserId, CreateConversationRequest request)
        {
            // Vérifier si une conversation existe déjà
            var existingConversation = await _chatRepository.GetConversationBetweenUsersAsync(
                currentUserId, request.ParticipantId);

            if (existingConversation != null)
            {
                return MapToDto(existingConversation, currentUserId);
            }

            // Créer une nouvelle conversation
            var conversation = new Conversation
            {
                ParticipantId = request.ParticipantId,
                ParticipantName = request.ParticipantName,
                CreatedBy = currentUserId,
                LastMessage = request.InitialMessage ?? "Conversation started",
                LastMessageAt = DateTime.UtcNow,
                UnreadCount = 0
            };

            var created = await _chatRepository.CreateConversationAsync(conversation);

            // Si un message initial est fourni, l'ajouter
            if (!string.IsNullOrEmpty(request.InitialMessage))
            {
                var message = new ChatMessage
                {
                    ConversationId = created.Id,
                    SenderId = currentUserId,
                    SenderName = (await _employeeRepository.GetByIdAsync(currentUserId))?.Name ?? "User",
                    Content = request.InitialMessage
                };
                await _chatRepository.CreateMessageAsync(message);
            }

            return MapToDto(created, currentUserId);
        }

        public async Task<IEnumerable<ChatMessageDto>> GetMessagesAsync(string conversationId, string userId, int page = 1, int limit = 50)
        {
            var conversation = await _chatRepository.GetConversationByIdAsync(conversationId);
            if (conversation == null)
                throw new KeyNotFoundException("Conversation not found");

            // Vérifier que l'utilisateur fait partie de la conversation
            if (conversation.CreatedBy != userId && conversation.ParticipantId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var messages = await _chatRepository.GetMessagesAsync(conversationId, page, limit);

            return messages.Select(m => new ChatMessageDto
            {
                Id = m.Id,
                ConversationId = m.ConversationId,
                SenderId = m.SenderId,
                SenderName = m.SenderName,
                Content = m.Content,
                CreatedAt = m.CreatedAt,
                IsOwn = m.SenderId == userId,
                IsRead = m.IsRead
            }).OrderBy(m => m.CreatedAt);
        }

        public async Task<ChatMessageDto> SendMessageAsync(string userId, string userName, SendMessageRequest request)
        {
            var conversation = await _chatRepository.GetConversationByIdAsync(request.ConversationId);
            if (conversation == null)
                throw new KeyNotFoundException("Conversation not found");

            // Vérifier que l'utilisateur fait partie de la conversation
            if (conversation.CreatedBy != userId && conversation.ParticipantId != userId)
                throw new UnauthorizedAccessException("Access denied");

            var message = new ChatMessage
            {
                ConversationId = request.ConversationId,
                SenderId = userId,
                SenderName = userName,
                Content = request.Content
            };

            var created = await _chatRepository.CreateMessageAsync(message);

            return new ChatMessageDto
            {
                Id = created.Id,
                ConversationId = created.ConversationId,
                SenderId = created.SenderId,
                SenderName = created.SenderName,
                Content = created.Content,
                CreatedAt = created.CreatedAt,
                IsOwn = true,
                IsRead = created.IsRead
            };
        }

        public async Task DeleteMessageAsync(string messageId, string userId)
        {
            var message = await _chatRepository.GetMessageByIdAsync(messageId);
            if (message == null)
                throw new KeyNotFoundException("Message not found");

            // Seul l'expéditeur peut supprimer son message
            if (message.SenderId != userId)
                throw new UnauthorizedAccessException("Access denied");

            await _chatRepository.DeleteMessageAsync(messageId);
        }

        public async Task MarkConversationAsReadAsync(string conversationId, string userId)
        {
            await _chatRepository.MarkMessagesAsReadAsync(conversationId, userId);
        }

        public async Task NotifyTypingAsync(string userId, string userName, TypingIndicatorDto indicator)
        {
            // Cette méthode est utilisée avec SignalR pour les notifications en temps réel
            indicator.UserId = userId;
            indicator.UserName = userName;
            // La logique de diffusion sera gérée par le hub SignalR
            await Task.CompletedTask;
        }

        public async Task NotifyMessageDeliveredAsync(string conversationId, string messageId)
        {
            // Cette méthode est utilisée avec SignalR pour les notifications en temps réel
            await Task.CompletedTask;
        }

        private ConversationDto MapToDto(Conversation conversation, string currentUserId)
        {
            var otherUserId = conversation.CreatedBy == currentUserId
                ? conversation.ParticipantId
                : conversation.CreatedBy;

            return new ConversationDto
            {
                Id = conversation.Id,
                ParticipantId = otherUserId,
                ParticipantName = conversation.ParticipantName,
                ParticipantAvatar = conversation.ParticipantAvatar,
                LastMessage = conversation.LastMessage,
                LastMessageAt = conversation.LastMessageAt,
                UnreadCount = conversation.UnreadCount,
                IsOnline = false // Sera mis à jour par SignalR
            };
        }
    }
}
