using WinchHunter.Client.Properties;

namespace WinchHunter.Client.Services
{
    public class BuildNumberService
    {

        public string ClientBuildNumber
        {
            get
            {
                return ClientBuild.Number;
            }
        }

        public BuildNumberService()
        {

        }


    }
}
