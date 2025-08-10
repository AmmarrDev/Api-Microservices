using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface IMenuCount
    {
        GetMenuCount MENU_COUNT(menuCount menuC);

    }
}
