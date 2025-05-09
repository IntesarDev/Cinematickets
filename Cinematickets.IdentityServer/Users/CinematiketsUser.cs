using System;
using Microsoft.AspNetCore.Identity;

namespace Cinematickets.IdentityServer.Users;

public class CinematiketsUser : IdentityUser
{
public string FullName { get; set; }

}
