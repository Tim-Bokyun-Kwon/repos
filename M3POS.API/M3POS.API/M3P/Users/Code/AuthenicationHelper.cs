//using M3.Dal.Entity;
//using M3.Dal.Harness;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Security.Cryptography;
//using System.Text;


//namespace M3.API.M3P.Users
//{
//    public class AuthenicationHelper
//    {
//        #region private constants
//        private const string ENCRYPTION_KEY = "714b4649-84e5-4513-a1d6-35cac3cf3c36";

//        private static Dictionary<string, UserInfo> s_users;
//        private static object s_lock;

//        static AuthenicationHelper()
//        {
//            s_users = new Dictionary<string, UserInfo>();
//            s_lock = new object();
//        }

//        #endregion


//        #region private static members
//        private static readonly byte[] s_Salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };

//        #endregion


//        #region public static methods
//        /// <summary>
//        /// Encrypt password
//        /// </summary>
//        /// <param name="password">password to be encrypted</param>
//        /// <returns></returns>
//        public static string Encrypt(string password)
//        {
//            byte[] clearBytes = Encoding.Unicode.GetBytes(password);
//            using (Aes encryptor = Aes.Create())
//            {
//                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(ENCRYPTION_KEY, s_Salt);
//                encryptor.Key = pdb.GetBytes(32);
//                encryptor.IV = pdb.GetBytes(16);
//                using (MemoryStream ms = new MemoryStream())
//                {
//                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
//                    {
//                        cs.Write(clearBytes, 0, clearBytes.Length);
//                        cs.Close();
//                    }
//                    string passwordEncrypted = Convert.ToBase64String(ms.ToArray());

//                    return passwordEncrypted;
//                }
//            }
//        }


//        private DAL_EN_Users FindUser(string userName)
//        {
//            DAL_EN_Users user = new DAL_EN_Users();
//            using (DalHarness harness = new DalHarness())
//            {
//                FilterOption idOp = new FilterOption() { Field = user.EMAIL, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
//                idOp.Field.ValueAsString = userName;

//                harness.Read(user, new List<FilterOption>() { idOp });
//            }

//            return user;
//        }

//        private DAL_EN_AuthenticationInfo FindAuthInfo(int userKey)
//        {

//            DAL_EN_AuthenticationInfo authInfo = new DAL_EN_AuthenticationInfo() { ParentKey = userKey };
//            using (DalHarness harness = new DalHarness())
//            {
//                harness.Read(authInfo);
//            }

//            return authInfo;
//        }

//        public bool LogIn(string userName, string password, out UserInfo userInfo)
//        {
//            userInfo = null;
//            DAL_EN_Users user = FindUser(userName);
//            if (user.Key > DalConst.KEY_UNDEFINED)
//            {
//                DAL_EN_AuthenticationInfo authInfo = FindAuthInfo(user.Key);
//                string encodedPw = Encrypt(password);
//                if (authInfo.Key > DalConst.KEY_UNDEFINED && authInfo.IsEmailVerified.Value && authInfo.PW.ValueAsString == encodedPw)
//                {
//                    UserInfo info = new UserInfo()
//                    {
//                        Key = user.Key,
//                        LastUpdatedTime = DateTime.Now,
//                        Token = Guid.NewGuid().ToString(),
//                        IsEmailVerified = authInfo.IsEmailVerified.Value
//                    };
//                    userInfo = info;
//                    RegisterUser(info);

//                    return true;
//                }
//            }

//            return false;
//        }

//        private DAL_EN_Users CreateUserEntity(string userName)
//        {

//            using (DalHarness harness = new DalHarness())
//            {
//                DAL_EN_Users user = new DAL_EN_Users();
//                user.EMAIL.Value = userName;
//                harness.Insert(user);

//                return user;
//            }
//        }

//        private UserInfo GenUserInfo(DAL_EN_Users user, DAL_EN_AuthenticationInfo authInfo)
//        {
//            return new UserInfo()
//            {
//                Key = user.Key,
//                LastUpdatedTime = DateTime.Now,
//                Token = Guid.NewGuid().ToString(),
//                IsEmailVerified = authInfo.IsEmailVerified.Value,
//                IsContactNumberVerified = authInfo.IsContactNumberVerified.Value
//            };
//        }

//        private void UpdateAuthInfo(DAL_EN_AuthenticationInfo authInfo)
//        {
//            using (DalHarness harness = new DalHarness())
//            {
//                harness.Update(authInfo);
//            }
//        }

//        private DAL_EN_AuthenticationInfo CreatAuthInfo(DAL_EN_Users user, string encodedPW)
//        {
//            if (user?.Key == DalConst.KEY_UNDEFINED)
//                return new DAL_EN_AuthenticationInfo();

//            using (DalHarness harness = new DalHarness())
//            {
//                DAL_EN_AuthenticationInfo authInfo = new DAL_EN_AuthenticationInfo() { ParentKey = user.Key };
//                authInfo.PW.Value = encodedPW;
//                harness.Insert(authInfo);

//                return authInfo;
//            }
//        }

//        public bool CreateAccount(string userName, string password, out UserInfo userInfo)
//        {
//            userInfo = null;
//            DAL_EN_Users user = FindUser(userName);
//            if (user.Key == DalConst.KEY_UNDEFINED)
//            {
//                user = CreateUserEntity(userName);
//            }

//            if (user.Key > DalConst.KEY_UNDEFINED)
//            {
//                string encodedPW = Encrypt(password);
//                DAL_EN_AuthenticationInfo authInfo = FindAuthInfo(user.Key);
//                if (authInfo.Key > DalConst.KEY_UNDEFINED)
//                {
//                    if (!authInfo.IsEmailVerified.Value)
//                    {
//                        authInfo.PW.Value = encodedPW;
//                        UpdateAuthInfo(authInfo);
//                        UserInfo info = GenUserInfo(user, authInfo);
//                        userInfo = info;
//                        RegisterUser(info);

//                        return true;
//                    }
//                    else
//                        return false;
//                }

//                //no record on auth information, create a new auth information
//                authInfo = CreatAuthInfo(user, encodedPW);

//                if (authInfo.Key > DalConst.KEY_UNDEFINED)
//                {
//                    UserInfo info = GenUserInfo(user, authInfo);
//                    userInfo = info;
//                    RegisterUser(info);

//                    return true;
//                }
//            }

//            return false;
//        }

//        public bool VerifiedEmail(UserInfo userInfo)
//        {
//            using (DalHarness harness = new DalHarness())
//            {
//                DAL_EN_AuthenticationInfo authInfo = FindAuthInfo(userInfo.Key);
//                if (authInfo.Key > DalConst.KEY_UNDEFINED)
//                {
//                    authInfo.IsEmailVerified.Value = true;
//                    userInfo.IsEmailVerified = true;
//                    harness.Update(authInfo);

//                    return true;
//                }

//                return false;
//            }
//        }

//        public bool IsTokenValid(string token, out UserInfo userInfo)
//        {
//            lock (s_lock)
//            {
//                userInfo = null;
//                if (s_users.TryGetValue(token, out userInfo))
//                {
//                    if (userInfo.IsTokenValid(token))
//                    {
//                        userInfo.LastUpdatedTime = DateTime.Now;
//                        userInfo.Token = Guid.NewGuid().ToString();

//                        return true;
//                    }
//                }
//            }

//            return false;
//        }

//        public void RegisterUser(UserInfo userInfo)
//        {
//            if (userInfo == null || string.IsNullOrWhiteSpace(userInfo.Token))
//                return;

//            lock (s_lock)
//            {
//                s_users[userInfo.Token] = userInfo;
//            }
//        }

//        public void UnregisterUser(UserInfo userInfo)
//        {
//            if (userInfo == null || string.IsNullOrWhiteSpace(userInfo.Token))
//                return;

//            lock (s_lock)
//            {
//                s_users.Remove(userInfo.Token);
//            }
//        }

//        #endregion

//    }
//}
