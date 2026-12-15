using System;
using System.Collections.Generic;

namespace AvaSem.Entities;

public partial class Client
{
    public int UserId { get; set; }

    public string? LName { get; set; }

    public string? FName { get; set; }

    public string? MName { get; set; }
}
