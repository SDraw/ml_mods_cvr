using ABI_RC.Core.Networking.IO.Instancing;

namespace ml_pin
{
    static class Utils
    {
        // Instance info
        public static bool IsInPublicInstance()
        {
            bool l_result = false;
            switch(Instances.CurrentInstancePrivacyType)
            {
                case Instances.InstancePrivacyType.Public:
                case Instances.InstancePrivacyType.GroupPublic:
                    l_result = true;
                    break;
            }
            return l_result;
        }

        public static bool IsInFriendsInstance()
        {
            bool l_result = false;
            switch(Instances.CurrentInstancePrivacyType)
            {
                case Instances.InstancePrivacyType.Friends:
                case Instances.InstancePrivacyType.FriendsOfFriends:
                case Instances.InstancePrivacyType.GroupPlus:
                    l_result = true;
                    break;
            }
            return l_result;
        }

        public static bool IsInPrivateInstance()
        {
            bool l_result = false;
            switch(Instances.CurrentInstancePrivacyType)
            {
                case Instances.InstancePrivacyType.EveryoneCanInvite:
                case Instances.InstancePrivacyType.OwnerMustInvite:
                case Instances.InstancePrivacyType.Group:
                    l_result = true;
                    break;
            }
            return l_result;
        }
    }
}
