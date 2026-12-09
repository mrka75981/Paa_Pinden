using Shared.DTOs;
using Shared.Models;
using System.Text.Json;

namespace PaaPindenBlazor.Services
{
    public class ChatAPIService : IChatAPIService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ChatAPIService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task CreateChatRoomAsync(ChatRoomDTO chatRoom)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            var productjson = JsonSerializer.Serialize(chatRoom);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"api/chat");
            request.Content = new StringContent(
                productjson,
                System.Text.Encoding.UTF8,
                "application/json");

            using var response = await httpClient.SendAsync(request);
        }

        public async Task CreateMessageAsync(ChatMessageDTO chatMessage)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            var productjson = JsonSerializer.Serialize(chatMessage);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/ChatMessage");
            request.Content = new StringContent(
                productjson,
                System.Text.Encoding.UTF8,
                "application/json");

            using var response = await httpClient.SendAsync(request);
        }

        public async Task CreatePictureAsync(ChatPictureDTO chatPicture)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            var productjson = JsonSerializer.Serialize(chatPicture);
            using var request = new HttpRequestMessage(HttpMethod.Post, $"/ChatPicture");
            request.Content = new StringContent(
                productjson,
                System.Text.Encoding.UTF8,
                "application/json");

            using var response = await httpClient.SendAsync(request);
        }

        public async Task DeleteMessageAsync(int chatmsgId)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/chat/{chatmsgId}");
            using var response = await httpClient.SendAsync(request);
        }

        public async Task DeletePictureAsync(string path)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/chat/{path}");
            using var response = await httpClient.SendAsync(request);
        }

        public async Task<ChatRoomResponseDTO> GetChatRoomAsync(string sender, string receiver)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/chat/{sender}/{receiver}");
            using var response = await httpClient.SendAsync(request);
            ChatRoomResponseDTO chatroom = await response.Content.ReadFromJsonAsync<ChatRoomResponseDTO>();
            return chatroom;
        }

        public async Task<List<ChatMessageDTO>> GetMessagesAsync(int chatroomId)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/chat/{chatroomId}");
            using var response = await httpClient.SendAsync(request);
            List<ChatMessageDTO> messages = await response.Content.ReadFromJsonAsync<List<ChatMessageDTO>>();

            return messages;
        }

        public async Task<List<ChatPictureDTO>> GetPictureAsync(int chatroomid)
        {
            using var httpClient = _httpClientFactory.CreateClient("PaaPindenClient");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/chat/{chatroomid}");
            using var response = await httpClient.SendAsync(request);
            List<ChatPictureDTO> pictures = await response.Content.ReadFromJsonAsync<List<ChatPictureDTO>>();

            return pictures;
        }
    }
}
