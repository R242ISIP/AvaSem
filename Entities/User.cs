using System;
using System.Collections.Generic;

namespace AvaSem.Entities;

public partial class User
{
    public int? RoleId { get; set; }

    public int? UserId { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }
}
