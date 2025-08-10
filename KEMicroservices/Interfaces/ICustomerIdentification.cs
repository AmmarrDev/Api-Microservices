using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Interfaces
{
    public interface ICustomerIdentification
    {
        GetMobileNoOutput ZBAPI_GET_MOBILE__NO(getMobileNo mobileNo);
        GetCAFromCLIOutput ZBAPI_GET_CA_FROM__CLI(getCAFromCLI getCLI);
        CheckConsumerCategoryOtput ZBAPI_CHK_CONSUMER_CATEGORY(checkConsumerCategory consumerCategory);
        CheckContractAccountOutput ZBAPI_CHECK_CONTRACT_ACCOUNT(checkContractAccount contractAccount);
        CheckContAccountDTSOutput ZBAPI_CHK_CONT_ACCOUNT_DTS(checkContAccountDTS contAccountDTS);
        CheckStarConsumerOutput ZBAPI_CHK_STAR_CONSUMER(checkStarConsumer starConsumer);
        CheckContractDTSOutput ZBAPI_CHK_CONTRACT_DTS(checkContractDTS contractDTS);
    }
}
