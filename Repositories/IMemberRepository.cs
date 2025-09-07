using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories
{
    public interface IMemberRepository
    {
        void Add(Member member);
        IEnumerable<Member> GetAll();
        Member GetById(int id);
    }
}
