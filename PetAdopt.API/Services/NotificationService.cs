using Microsoft.AspNetCore.SignalR;
using PetAdopt.API.Hubs;
using PetAdopt.BLL.Services.Interfaces;

namespace PetAdopt.API.Services;

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    // إشعار للـ Adopter لما يتغير status الطلب
    public async Task SendAdoptionStatusAsync(int adopterId, string petName, string status)
    {
        await _hubContext.Clients
            .Group($"user_{adopterId}")
            .SendAsync("AdoptionStatusChanged", new
            {
                PetName = petName,
                Status = status,
                Message = $"Your adoption request for '{petName}' has been {status}.",
                Timestamp = DateTime.UtcNow
            });
    }

    // إشعار للـ Owner لما يجيه طلب جديد
    public async Task SendNewRequestAsync(int ownerId, string adopterName, string petName)
    {
        await _hubContext.Clients
            .Group($"user_{ownerId}")
            .SendAsync("NewAdoptionRequest", new
            {
                AdopterName = adopterName,
                PetName = petName,
                Message = $"{adopterName} sent an adoption request for '{petName}'.",
                Timestamp = DateTime.UtcNow
            });
    }
}