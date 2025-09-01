using System;

namespace Domain.Entities;

public class Student
{
public int StudentId { get; set; }
public string StudentCode { get; set; }
public string StudentFullName { get; set; }
public int Gender { get; set; }
public DateOnly Dob { get; set; }
public string Email { get; set; }
public string Phone { get; set; }
public int SchoolId { get; set; }
public int Stage { get; set; }
public char Section { get; set; }
public bool IsActive { get; set; }
public DateOnly JoinDate { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }

}
