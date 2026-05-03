using System;
using System.Collections.Generic;
using System.Text;

namespace PetAdopt.BLL.Services.Interfaces
{
    public interface INotificationService
    {
        Task SendAdoptionStatusAsync(int adopterId, string petName, string status);
        Task SendNewRequestAsync(int ownerId, string adopterName, string petName);
    }
}
