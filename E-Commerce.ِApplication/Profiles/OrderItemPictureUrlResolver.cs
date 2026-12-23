using AutoMapper;
using E_Commerce._ِApplication.DTOS.Order;
using E_Commerce._ِApplication.Profiles;
using E_Commerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    public class OrderItemPictureUrlResolver(IOptions<UserSettings> options) : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly UserSettings _userSettings = options.Value;
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.Product.PictureUrl))
                return string.Empty;

            return $"{_userSettings.BaseUrl}{source.Product.PictureUrl}";
        }
    }
}
