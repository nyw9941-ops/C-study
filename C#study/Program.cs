namespace C_study
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.Write("당신의 이름은 무엇입니까?");
            //string name = Console.ReadLine();
            //Console.Write("당신의 나이는 얼마입니까?");
            //string age = Console.ReadLine();
            //Console.Write("당신의 성별은 무엇입니까?");
            //string male = Console.ReadLine();
            //Console.WriteLine("당신의 이름이 {0}이고, 나이는{1}이며, 성별은 {2}가 맞습니까?", name, age, male);

            //// ( alt + 방향키는 문단 위치 변경 가능)
            //// 변수 선언
            //int iA;
            ////변수의 정의
            //int iB = 0;
            ////변수 대입
            //iA = 15;

            //// 숫자만 넣어야함 숫자가 아닌 것이 들어갔을 경우 꺼짐, ctrl + k > c or u 전체 주석처리 o,x
            //Console.Write("첫번째 숫자를 입력해주세요 :");
            //iA = int.Parse(Console.ReadLine());
            //// int.TryParse(Console.ReadLine(), out iA);
            //Console.Write("두번째 숫자를 입력해주세요 :");
            //iB = int.Parse(Console.ReadLine());
            ////변수의 덧셈
            //int iC = iA + iB;
            //Console.WriteLine("iA + iB = {0} ", iC);
            ////변수의 뺄셈
            //int iD = iA - iB;
            //Console.WriteLine("iA - iB = {0} ", iC);
            ////변수의 곱셈
            //iC = iA * iB;
            //Console.WriteLine("iA * iB = {0} ", iC);
            ////변수의 나눗셈
            //iC = iA / iB;
            //Console.WriteLine("iA / iB = {0} ", iC);
            ////변수의 나머지
            //iC = iA % iB;
            //Console.WriteLine("iA % iB = {0} ", iC);
            

         
            //float함수는 f 넣어야함 double 은 d > 명시를 위함
            float fA = 10.1f;
            float fB = 0.5f;
            double dA = 10.0d;

            // 일렬로 만들고 alt+shift 누르면 동일한 라인이 선택됨
            // 0:f2 소수점 둘째자리까지 표현
            Console.Write("첫번째 숫자를 입력해주세요 :");
            fA = float.Parse(Console.ReadLine());
            // int.TryParse(Console.ReadLine(), out iA);
            Console.Write("두번째 숫자를 입력해주세요 :");
            fB = float.Parse(Console.ReadLine());
            float fC = fA + fB;
            Console.WriteLine("fA + fB = {0:f2} ", fC);
            //변수의 뺄셈
            float fD = fA - fB;
            Console.WriteLine("fA - fB = {0:f2} ", fC);
            //변수의 곱셈
            fC = fA * fB;
            Console.WriteLine("fA * fB = {0:f2} ", fC);
            //변수의 나눗셈
            fC = fA / fB;
            Console.WriteLine("fA / fB = {0:f2} ", fC);
            //변수의 나머지
            fC = fA % fB;
            Console.WriteLine("fA % fB = {0:f2} ", fC);
        }
    }
}
