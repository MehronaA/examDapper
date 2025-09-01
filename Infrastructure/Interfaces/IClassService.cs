using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IClassService
{
    List<Classes> GetClasses();
    int CreateClass(Classes classes);
    int UpdateClass(Classes classes);
    int DeleteClass(int id);
}
