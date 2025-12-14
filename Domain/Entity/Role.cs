using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public UserType Code { get; set; }

    }
}
