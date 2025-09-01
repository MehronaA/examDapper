using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Services;

public class ParentService : IParentService
{
    private readonly DataContext _context = new();
    public int CreateParent(Parent parent)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "insert into parent(parentCode,parentFullName,email,phone) values(@parentCode,@parentFullName,@email,@phone)";
        var result = connection.Execute(cmd, parent);
        return result;
    }

    public int DeleteParent(int id)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "delete from parent where parentId =@id";
        var result = connection.Execute(cmd, new {id});
        return result;
    }

    public List<Parent> GetParents()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "select * from parent";
        var parents = connection.Query<Parent>(cmd).ToList();
        return parents;
    }

    public int UpdateParent(Parent parent)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        var cmd = "update parent set parentCode=@parentCode,parentFullName=@parentFullName,email=@email,phone=@phone where parentId=@parentId";
        var result = connection.Execute(cmd, parent);
        return result;
    }
}
