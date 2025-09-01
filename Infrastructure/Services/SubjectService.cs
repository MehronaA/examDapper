using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class SubjectService : ISubjectService
{
    private readonly DataContext _context = new();

    public int CreateSubject(Subject subject)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into subject(title,schoolId,stage,term,carryMark) values(@title,@schoolId,@stage,@term,@carryMark)";
        var result = connection.Execute(cmd, subject);
        return result;

    }

    public int DeleteSubject(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from subject where subjectId=@id";
        var result = connection.Execute(cmd, new { id });
        return result;
    }

    public List<Subject> GetSubjects()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from subject";
        var subjects = connection.Query<Subject>(cmd).ToList();
        return subjects;
    }

    public int UpdateSubject(Subject subject)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update subject set title=@title,schoolId=@schoolId,stage=@stage,term=@term,carryMark=@carryMark where subjectId=@subjectId ";
        var result = connection.Execute(cmd, subject);
        return result;
    }
}
