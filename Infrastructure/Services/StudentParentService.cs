using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class StudentParentService : IStudentParentService
{
    private readonly DataContext _context = new();

    public int CreateStudentParent(StudentParent studentParent)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cdm = "insert into studentparent(studentId,parentId,relationship) values(@studentId,@parentId,@relationship)";
        var result = connection.Execute(cdm, studentParent);
        return result;
    }

    public int DeleteStudentParent(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from studentparent where studentparentId=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }

    public List<StudentParent> GetStudentParents()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from studentparent";
        var studentparents = connection.Query<StudentParent>(cmd).ToList();
        return studentparents;
    }

    public int UpdateStudentParent(StudentParent studentParent)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cdm = "update studentparent set studentId=@studentId,parentId=@parentId,relationship=@relationship where studentparentId=@studentparentId";
        var result = connection.Execute(cdm, studentParent);
        return result;
    }
    
}
