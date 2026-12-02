using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KataCSharp.HackerRank.Combinations
{
	public class SelectDevelopmentTeams
	{
		// n!/((n-k)!*k!)

		[Theory]
		[InlineData(6,3,20)]
		public void Test(int participants, int possibleMembersInTeam, int expectedResult)
		{
			//var res = CountTeams(participants, possibleMembersInTeam);

			var res = FF(5);

		}

		public int CountTeams(int participants, int possibleMembersInTeam)
		{

			return 0;
		}  


		private int FindFactorial(int n)
		{
			int f = 1;
			for (int i = n; i > 0; i--)
			{
				f *= i;
			}
			return f;
		}

		public int FF(int n, int f=1)
		{

			if (n >= 1) return n;

			var ff = FF(n - 1, f);
			var res = ff * f;
			return res;
		}

	}
}
