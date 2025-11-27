using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.Utils
{
    public class CommonEnum
    {
        public static Common SUCCESS = new Common("message.common.success", null);
        public static Common FAILED = new Common("message.common.failed", null);
        public static Common UNAUTHORIZED = new Common("message.common.unauthorized", null);
        public static Common DATA_NONEXISTENCE = new Common("message.common.data.nonexistence", null);
        public static Common SERVER_ERROR = new Common("message.common.server.error", null);
        public static Common PARAMETERS_MISSING = new Common("message.common.parameters.missing", null);
        public static Common TIMEOUT = new Common("message.common.timeout", null);
        public static Common DATA_ALREADY_EXISTS = new Common("message.common.data.already.exists", null);
        public static Common LOGIN_EXPIRED = new Common("message.common.login.expired", null);
        public static Common AUTH_FAILED = new Common("message.common.auth.failed", null);
        public static Common DELETE_FAILD = new Common("message.common.delete.faild", null);
        public static Common INSERT_FAILD = new Common("message.common.auth.failed", null);
        public static Common DATA_DELETED = new Common("message.common.data.deleted", null);
        public static Common ID_MISSING = new Common("message.common.id.missing", null);
        public static Common UPGRADE = new Common("message.common.upgrade", null);
        public static Common FREQUENT_OPERATION = new Common("message.common.frequent.operation", null);
        public static Common UPLOAD_LIMIT = new Common("message.common.upload.limit", null);
        public static Common DOWNLOAD_LIMIT = new Common("message.common.download.limit", null);
        public static Common GATEWAY_ERROR = new Common("message.common.gateway.error", null);
    }
}
