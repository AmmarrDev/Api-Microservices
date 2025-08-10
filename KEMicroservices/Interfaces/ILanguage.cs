using KEMicroservices.Database;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ILanguage
    {
        Language GET_LANGUAGE(getLanguage getLang);
        int SET_LANGUAGE(setLanguage setLang);
        int UPDATE_LANGUAGE(updateLanguage updateLang);
    }
}
