using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json;
namespace BlogSite.Core.Security
{
    public class CredentialManager
    {
        /*
 *	Use this code snippet in your app.
 *	If you need more information about configurations or implementing the sample code, visit the AWS docs:
 *	https://aws.amazon.com/developer/language/net/getting-started
 */
        public static async Task<string> GetSecret()
        {
            string secretName = "prod/sql";
            string region = "ap-southeast-2";

            IAmazonSecretsManager client = new AmazonSecretsManagerClient();

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            GetSecretValueResponse response;

            try
            {
                response = await client.GetSecretValueAsync(request);
            }
            catch (Exception e)
            {
                // For a list of the exceptions thrown, see
                // https://docs.aws.amazon.com/secretsmanager/latest/apireference/API_GetSecretValue.html
                throw e;
            }

            string secret = response.SecretString;

            return secret;
        }

        public static string GetPassword()
        {
            //aws start to charge for secret manager usage. return value directly to reduce cost
            return "123Jing!@#";
            string secret = GetSecret().Result;
            return JsonConvert.DeserializeObject<Dictionary<string, string>>(secret)["password"];
        }

        public static string GetFullConnectionString(string connectionString)
        {
            return $"{connectionString}Password={GetPassword()};";
        }


    }
    
}
