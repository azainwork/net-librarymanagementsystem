using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Entities;

namespace LibraryManagementSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly List<Member> members = new List<Member>();
        private int nextId = 1;

        public void Add(Member member)
        {
            member.Id = nextId++;
            members.Add(member);
        }

        public IEnumerable<Member> GetAll() => members;

        public Member GetById(int id) => members.FirstOrDefault(m => m.Id == id);
    }
}
