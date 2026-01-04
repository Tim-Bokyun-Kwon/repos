using M3.API.M3P.Auth;
using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.WebApiClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace M3.Rendering.Tools
{
    public static class Helper_Users
    {
        public static DAL_EN_Users GetLocalUsersByKey(int aUserKey)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users() { Key = aUserKey };
                harness.Read(user);

                return user;
            }
        }

        private class tempData
        {
            public Dictionary<string, string> user { get; set; }
        }

        private class TempUser
        {
            public string PKEY { get; set; }
            public string CONTACT { get; set; }
            public string EMAIL { get; set; }
            public string FNAME { get; set; }
            public string LNAME { get; set; }
            public string ISCONSCENTPROMO { get; set; }
            public string STORE_CREDIT_BALANCE { get; set; }
            public string PW { get; set; }
            public string Token { get; set; }
            public string TokenExpiryDate { get; set; }
            public string IsActive { get; set; }
        }

        private static DAL_EN_Users CreateNewUser(TempUser tempUserData)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users newUser = new DAL_EN_Users();
                newUser.PKEY.ValueAsString = tempUserData.PKEY;
                newUser.CONTACT.ValueAsString = tempUserData.CONTACT;
                newUser.EMAIL.ValueAsString = tempUserData.EMAIL;
                newUser.FNAME.ValueAsString = tempUserData.FNAME;
                newUser.LNAME.ValueAsString = tempUserData.LNAME;
                newUser.ISCONSCENTPROMO.ValueAsString = tempUserData.ISCONSCENTPROMO;
                newUser.STORE_CREDIT_BALANCE.ValueAsString = tempUserData.STORE_CREDIT_BALANCE;
                newUser.PW.ValueAsString = tempUserData.PW;
                newUser.Token.ValueAsString = tempUserData.Token;
                newUser.TokenExpiryDate.ValueAsString = tempUserData.TokenExpiryDate;
                newUser.IsActive.ValueAsString = tempUserData.IsActive;

                harness.Insert(newUser);

                return newUser;
            }
        }

        private static bool IsSameUser(DAL_EN_Users userFromApi, DAL_EN_Users userLocal)
        {
            if (userLocal.CONTACT.Value == userFromApi.CONTACT.Value || userLocal.EMAIL.Value == userFromApi.EMAIL.Value)
                return true;

            return false;
        }

        private static void UpdateLocalUserData(DAL_EN_Users user, TempUser tempUserData)
        {
            if (user.Key != DalConst.KEY_UNDEFINED && !user.PKEY.ToString().Equals(tempUserData.PKEY))
            {
                //changing existing user's key
                UserManager userManager = new UserManager();
                var tempUserKey = DalConst.KEY_UNDEFINED;
                if (int.TryParse(tempUserData.PKEY, out tempUserKey))
                {
                    var existingUser = userManager.GetUserByKey(tempUserKey);
                    if (existingUser.Key != DalConst.KEY_UNDEFINED && !IsSameUser(user, existingUser))
                    {
                        using (DalHarness harness = new DalHarness())
                        {
                            int nextKey = harness.GetMaxKeyFromCache(user.TableName);
                            existingUser.Key = nextKey;
                            harness.Update(existingUser);
                        }
                    }
                }
            }

            using (DalHarness harness = new DalHarness())
            {
                var tempUserKey = DalConst.KEY_UNDEFINED;
                if (user.Key.ToString() != tempUserData.PKEY && int.TryParse(tempUserData.PKEY, out tempUserKey))
                {
                    user.Key = tempUserKey;
                }
                user.CONTACT.ValueAsString = tempUserData.CONTACT;
                user.EMAIL.ValueAsString = tempUserData.EMAIL;
                user.FNAME.ValueAsString = tempUserData.FNAME;
                user.LNAME.ValueAsString = tempUserData.LNAME;
                user.ISCONSCENTPROMO.ValueAsString = tempUserData.ISCONSCENTPROMO;
                user.STORE_CREDIT_BALANCE.ValueAsString = tempUserData.STORE_CREDIT_BALANCE;
                user.PW.ValueAsString = tempUserData.PW;
                user.Token.ValueAsString = tempUserData.Token;
                user.TokenExpiryDate.ValueAsString = tempUserData.TokenExpiryDate;
                user.IsActive.ValueAsString = tempUserData.IsActive;
                harness.Update(user);
            }
        }

        private static DAL_EN_Users ProcessUserData(TempUser tempUserData)
        {
            DAL_EN_Users user = new DAL_EN_Users();
            if (tempUserData != null)
            {
                UserManager userManager = new UserManager();
                if (!string.IsNullOrEmpty(tempUserData.CONTACT))
                {
                    var users = userManager.GetUsersByContact(tempUserData.CONTACT);
                    if (users.Count > 0)
                    {
                        user = users[0] as DAL_EN_Users;
                    }
                }
                else if (user.Key == DalConst.KEY_UNDEFINED && !string.IsNullOrEmpty(tempUserData.EMAIL))
                {
                    user = userManager.GetUserById(tempUserData.EMAIL);
                }
                else if (!string.IsNullOrEmpty(tempUserData.FNAME) && !string.IsNullOrEmpty(tempUserData.LNAME))
                {
                    user = userManager.GetUserByFirstAndLastName(tempUserData.FNAME, tempUserData.LNAME);
                }

                if (user.Key == DalConst.KEY_UNDEFINED &&
                    ((!string.IsNullOrEmpty(tempUserData.CONTACT)) ||
                        !string.IsNullOrEmpty(tempUserData.EMAIL) ||
                        (!string.IsNullOrEmpty(tempUserData.FNAME) && !string.IsNullOrEmpty(tempUserData.LNAME)))
                    )
                {
                    user = CreateNewUser(tempUserData);
                }
                else if (user.Key != DalConst.KEY_UNDEFINED)
                {
                    UpdateLocalUserData(user, tempUserData);
                }
            }

            return user;
        }

        public static DAL_EN_Users GetUserByContactFromAPI(string contact)
        {
            DAL_EN_Users user = new DAL_EN_Users();
            if (string.IsNullOrEmpty(contact))
            {
                return user;
            }

            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/Auth/GetUserInfoByContact?storeId={WebApiClient_Manager.EncryptedStoreId}&&contact={contact}";
                var request = WebRequest.CreateHttp(requestUri);
                request.Method = "GET";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    var responseJSON = myStreamReader.ReadToEnd();
                    TempUser tempUserData = JsonConvert.DeserializeObject<TempUser>(responseJSON);
                    user = ProcessUserData(tempUserData);

                    return user;
                }
            }
            catch (Exception ex)
            {
                return user;
            }

        }

        public static DAL_EN_Users GetUserByUserKey(int userKey)
        {
            try
            {
                if (userKey == DalConst.KEY_UNDEFINED)
                    return new DAL_EN_Users();

                string requestUri = $"{WebApiClient_Manager.APIServerUri}/Auth/GetUserInfo?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}";
                var request = WebRequest.CreateHttp(requestUri);
                request.Method = "GET";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    var responseJSON = myStreamReader.ReadToEnd();
                    TempUser tempUserData = JsonConvert.DeserializeObject<TempUser>(responseJSON);
                    var user = ProcessUserData(tempUserData);

                    return user;
                }
            }
            catch (Exception e)
            {
                return new DAL_EN_Users();
            }
        }

        public static int CreateOrUpdateUsersFromAPI(int aUserKey)
        {
            try
            {
                if (aUserKey == DalConst.KEY_UNDEFINED)
                    return DalConst.KEY_UNDEFINED;

                string requestUri = $"{WebApiClient_Manager.APIServerUri}/Auth/GetUserInfo?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={aUserKey}";
                var request = WebRequest.CreateHttp(requestUri);
                request.Method = "GET";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    var responseJSON = myStreamReader.ReadToEnd();
                    TempUser tempUserData = JsonConvert.DeserializeObject<TempUser>(responseJSON);
                    var user = ProcessUserData(tempUserData);

                    return user.Key;
                }
            }
            catch (Exception e)
            {
                return DalConst.KEY_UNDEFINED;
            }

        }


        public static DAL_EN_Users CreateUserFromAPIByContact(string contact)
        {
            DAL_EN_Users user = new DAL_EN_Users();
            try
            {
                if (string.IsNullOrEmpty(contact))
                    return user;

                string requestUri = $"{WebApiClient_Manager.APIServerUri}/Auth/CreateUserByContact?storeId={WebApiClient_Manager.EncryptedStoreId}&&contact={contact}";
                var request = WebRequest.CreateHttp(requestUri);
                request.Method = "GET";
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                {
                    var responseJSON = myStreamReader.ReadToEnd();
                    TempUser tempUserData = JsonConvert.DeserializeObject<TempUser>(responseJSON);
                    user = ProcessUserData(tempUserData);

                    return user;
                }
            }
            catch (Exception e)
            {
                return user;
            }
        }

        public static DAL_EN_Users GetUsersByContactNumber(string aContactNumber)
        {
            DAL_EN_Users user = new DAL_EN_Users();
            FilterOption op = new FilterOption();
            op.Field = user.CONTACT;
            op.Field.ValueAsString = aContactNumber;
            op.OPBefore = FieldOperator.And;
            op.Operator = FieldOperator.Equal;

            using (DalHarness harness = new DalHarness())
            {
                harness.Read(user, new List<FilterOption>() { op });

                return user;
            }
        }
    }
}
