using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Service.Abstraction;
using Services.Hubs;
using Shared.DTOs.Notification;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub, INotificationHub> _hubContext;
        private readonly IMapper _mapper;

        public NotificationService(IUnitOfWork unitOfWork, IHubContext<NotificationHub, INotificationHub> hubContext, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
            _mapper = mapper;
        }

        public async Task SendNotificationAsync(string userId, string title, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false
            };

            await _unitOfWork.Repository<Notification, int>().AddAsync(notification);
            await _unitOfWork.CompleteAsync();

            var notificationDto = _mapper.Map<NotificationDto>(notification);

            // إرسال الإشعار لحظياً عبر SignalR
            await _hubContext.Clients.User(userId).ReceiveNotification(notificationDto);
        }

        public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId)
        {
            var notifications = await _unitOfWork.Repository<Notification, int>().GetTable()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<NotificationDto>>(notifications);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _unitOfWork.Repository<Notification, int>().GetByIdAsync(notificationId);

            if (notification == null)
                throw new NotFoundException("الإشعار غير موجود.");

            if (notification.UserId != userId)
                throw new ForbiddenException("غير مصرح لك بتعديل حالة هذا الإشعار.");

            notification.IsRead = true;

            _unitOfWork.Repository<Notification, int>().Update(notification);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}