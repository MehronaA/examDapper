using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IParentService
{
    List<Parent> GetParents();
    int CreateParent(Parent parent);
    int UpdateParent(Parent parent);
    int DeleteParent(int id);
}
