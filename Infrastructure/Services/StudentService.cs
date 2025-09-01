using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext _context = new();

    public int CreateStudent(Student student)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into student(studentCode,studentFullName,gender,dob,email,phone,schooleId,stage,section,isActive,joinDate) values(@studentCode,@studentFullName,@gender,@dob,@email,@phone,@schooleId,@stage,@section,@isActive,@joinDate)";
        var result = connection.Execute(cmd, student);
        return result;
    }

    public int DeleteStudent(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from student where studentId=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }

    public List<Student> GetStudents()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from student";
        var students = connection.Query<Student>(cmd).ToList();
        return students;
    }

    public int UpdateStudent(Student student)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update student set studentCode=@studentCode,studentFullName=@studentFullName,gender=@gender,dob=@dob,email=@email,phone=@phone,schooleId=@schooleId,stage=@stage,section=@section,isActive=@isActive,joinDate=@joinDate where studentId=@studentId";
        var result = connection.Execute(cmd, student);
        return result;  
    }
}
