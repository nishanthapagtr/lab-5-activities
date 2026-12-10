using System;
using System.Collections.Generic;

/// <summary>
/// Sign up, log in and profile changes. Stores users in users.json.
/// </summary>
public class AuthService
{
    private List<User> users;
    private JsonRepository<User> repository;

    public AuthService(JsonRepository<User> repository)
    {
        this.repository = repository;
        users = repository.Load();
    }

    public bool HasUsers
    {
        get { return users.Count > 0; }
    }

    public User FindUser(string username)
    {
        foreach (User u in users)
        {
            if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                return u;
        }
        return null;
    }

    // ------------------------------------------------------------ Task 2
    /// <summary>
    /// Creates a new account. The first account becomes Admin; every other account is Staff.
    /// </summary>
    public User SignUp(string username, string displayName, string email, string password)
    {
       if (FindUser(username) != null)
        throw new DuplicateUserException(username);

    string salt = PasswordHasher.CreateSalt();
    User user = new User();
    user.Username = username;
    user.DisplayName = displayName;
    user.Email = email;
    user.Role = users.Count == 0 ? "Admin" : "Staff";
    user.Salt = salt;
    user.PasswordHash = PasswordHasher.Hash(password, salt);
    user.CreatedOn = DateTime.Now;

    users.Add(user);
    repository.Save(users);
    Logger.GetInstance().Log("New account " + username + " (" + user.Role + ").");
    return user;
}


    /// <summary>
    /// Returns the user if the username and password are right, otherwise null.
    /// </summary>
    public User LogIn(string username, string password)
    {
        User user = FindUser(username);
        if (user == null || !PasswordHasher.Verify(password, user.Salt, user.PasswordHash))
        {
            Logger.GetInstance().Log("Failed log in for " + username + ".");
            return null;
        }

        user.LastLogin = DateTime.Now;
        repository.Save(users);
        return user;   // TODO (Task 2)
    }

    // ------------------------------------------------------------ Profile
    public void UpdateProfile(User user, string displayName, string email)
    {
        user.DisplayName = displayName;
        user.Email = email;
        repository.Save(users);
        Logger.GetInstance().Log("Updated profile.");
    }

    // ------------------------------------------------------------ Task 3
    /// <summary>
    /// Changes the password if currentPassword is right. Returns false if it is wrong.
    /// </summary>
    public bool ChangePassword(User user, string currentPassword, string newPassword)
    {
        if (!PasswordHasher.Verify(currentPassword, user.Salt, user.PasswordHash))
            return false;

        user.Salt = PasswordHasher.CreateSalt();
        user.PasswordHash = PasswordHasher.Hash(newPassword, user.Salt);
        repository.Save(users);
        Logger.GetInstance().Log("Changed password.");
        return true;   // TODO (Task 3)
    }
}
