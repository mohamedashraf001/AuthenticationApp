using DataAccessLayer.Data;
using LMSApi.App.Atrributes;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMSApi.App.Atrributes
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class CheckPermissionAttribute(string permissionRouteName) : Attribute
    {
        public string permissionRouteName { get; set; } = permissionRouteName;
    }
}






