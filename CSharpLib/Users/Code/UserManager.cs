using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Collections.Generic;
using System.Linq;

namespace M3.API.M3P.Auth
{
    public class UserManager
    {
        public DAL_EN_Users GetUserById(string userId)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                FilterOption opLowToday = new FilterOption();
                opLowToday.Field = user.EMAIL.Clone();
                opLowToday.Field.ValueAsString = userId;
                opLowToday.Operator = FieldOperator.Equal;
                opLowToday.OPBefore = FieldOperator.And;

                List<FilterOption> filters = new List<FilterOption>();
                filters.Add(opLowToday);

                List<DalEntity> users = harness.ReadEntities(user, filters);

                return users.Count == 0 ? user : users.FirstOrDefault() as DAL_EN_Users;
            }
        }

        public DAL_EN_Users GetUserByFirstAndLastName(string fName, string lName)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                FilterOption opFName = new FilterOption();
                opFName.Field = user.FNAME.Clone();
                opFName.Field.ValueAsString = fName;
                opFName.Operator = FieldOperator.Equal;
                opFName.OPBefore = FieldOperator.And;

                FilterOption opLName = new FilterOption();
                opLName.Field = user.LNAME.Clone();
                opLName.Field.ValueAsString = lName;
                opLName.Operator = FieldOperator.Equal;
                opLName.OPBefore = FieldOperator.And;

                List<FilterOption> filters = new List<FilterOption>() { opFName, opLName };

                List<DalEntity> users = harness.ReadEntities(user, filters);

                return users.Count == 0 ? user : users.FirstOrDefault() as DAL_EN_Users;
            }
        }

        public DAL_EN_Users GetUserByKey(int userKey)
        {
            using (DalHarness harness = new DalHarness())
            {
                return harness.Read(new DAL_EN_Users() { Key = userKey }) as DAL_EN_Users;
            }
        }

        public List<DalEntity> GetUsersByContact(string contact)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                FilterOption opContact = new FilterOption() { Field = user.CONTACT.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                opContact.Field.ValueAsString = contact;


                List<FilterOption> filters = new List<FilterOption>() { opContact };

                List<DalEntity> users = harness.ReadEntities(user, filters);

                return users.Where(u => u is DAL_EN_Users _Users && (string.IsNullOrEmpty(_Users.IsActive.ValueAsString) || _Users.IsActive.Value)).ToList();

            }
        }

        public DAL_EN_Users GetActiveUserByContact(string contact)
        {
            DAL_EN_Users userFound = new DAL_EN_Users();
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                FilterOption opContact = new FilterOption() { Field = user.CONTACT.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                opContact.Field.ValueAsString = contact;


                List<FilterOption> filters = new List<FilterOption>() { opContact };

                List<DalEntity> users = harness.ReadEntities(user, filters);

                var activeUsers = users.Where(u => u is DAL_EN_Users _Users && (string.IsNullOrEmpty(_Users.IsActive.ValueAsString) || _Users.IsActive.Value)).ToList();
                if (activeUsers.Count == 1)
                {
                    return activeUsers.First() as DAL_EN_Users;
                }
                else if (activeUsers.Count > 1)
                {
                    foreach (var userEntity in users)
                    {
                        var localUser = userEntity as DAL_EN_Users;
                        if (userFound.Key != DalConst.KEY_UNDEFINED && localUser.IsActive.Value && string.IsNullOrEmpty(localUser.EMAIL.Value))
                        {
                            user.IsActive.Value = false;
                            UpdateUser(user);
                        }

                        if (!string.IsNullOrEmpty(user.EMAIL.Value))
                        {
                            userFound = user;
                        }
                    }
                }

                if (userFound.Key == DalConst.KEY_UNDEFINED && activeUsers.Count > 0)
                    userFound = activeUsers.First() as DAL_EN_Users;

                return userFound;
            }
        }



        public DAL_EN_Users GetUserByToken(string token)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                FilterOption opLowToday = new FilterOption();
                opLowToday.Field = user.Token.Clone();
                opLowToday.Field.ValueAsString = token;
                opLowToday.Operator = FieldOperator.Equal;
                opLowToday.OPBefore = FieldOperator.And;

                List<FilterOption> filters = new List<FilterOption>();
                filters.Add(opLowToday);

                List<DalEntity> users = harness.ReadEntities(user, filters);

                return users.Count == 0 ? user : users.FirstOrDefault() as DAL_EN_Users;
            }
        }

        public DAL_EN_Users GetUserByIDKey(string userIdKey)
        {
            DAL_EN_Users user = new DAL_EN_Users();
            int key = DalConst.KEY_UNDEFINED;
            string keyDecrypted = string.Empty;
            try
            {
                keyDecrypted = EncryptionHelper.Decrypt(userIdKey);
                if (int.TryParse(keyDecrypted, out key))
                {
                    user = GetUserByKey(key);
                }
            }
            catch
            {
            }

            return user;
        }

        public List<DalEntity> FindVerification(string contactNumber)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Verifications verfication = new DAL_EN_Verifications();
                FilterOption opLowToday = new FilterOption();
                opLowToday.Field = verfication.Contact.Clone();
                opLowToday.Field.ValueAsString = contactNumber;
                opLowToday.Operator = FieldOperator.Equal;
                opLowToday.OPBefore = FieldOperator.And;

                List<FilterOption> filters = new List<FilterOption>();
                filters.Add(opLowToday);

                return harness.ReadEntities(verfication, filters);
            }
        }

        public DAL_EN_Users ChangePassword(DAL_EN_Users user, string pw)
        {
            if (user == null || user.Key == DalConst.KEY_UNDEFINED)
                return user;

            using (DalHarness harness = new DalHarness())
            {
                user.IsActive.Value = false;
                user.PW.Value = EncryptionHelper.Encrypt(pw);

                harness.Update(user);

                return user;
            }
        }

        public DAL_EN_Users CreateUser(string userId, string pw)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                user.EMAIL.Value = userId;
                user.PW.Value = EncryptionHelper.Encrypt(pw);

                harness.Insert(user);

                return user;
            }
        }

        public DAL_EN_Users CreateUserByContact(string contact)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users user = new DAL_EN_Users();
                user.CONTACT.Value = contact;
                user.IsActive.Value = true;

                harness.Insert(user);

                return user;
            }
        }

        public void UpdateUser(DAL_EN_Users user)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Update(user);
            }
        }

        public void DeleteUser(DAL_EN_Users user)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Delete(user);
            }
        }


        public void InsertUser(DAL_EN_Users user)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Insert(user);
            }
        }

        public string ValidatePassword(string password)
        {
            if (password.Length < 8)
            {
                return "Minimum length is 8.";
            }

            return string.Empty;
        }


        public void UpdateVerification(DAL_EN_Verifications verification)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Update(verification);
            }
        }
    }
}
