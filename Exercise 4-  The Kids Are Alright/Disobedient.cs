using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_4___The_Kids_Are_Alright
{
   
        class  DisobedientKid : Kid  //child class inheriting from parent class
        { 
           public override void PrintMessage()
            {
                Console.WriteLine("Child class took over!");
            }
        }
    }

