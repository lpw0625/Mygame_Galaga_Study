using System;
using System.Collections.Generic;
using System.Threading;

namespace Galaga_mygame_1
{
    internal class Program
    {
        // 게임 오브젝트의 위치를 표현하기 위한 구조체
        struct GameObject
        {
            public int X;
            public int Y;
            public char Character;
            public ConsoleColor Color;
        }

        static void Main(string[] args)
        {
            // 콘솔 창 초기 설정
            Console.Title = "Star Galaxy";
            Console.CursorVisible = false;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            // 타이틀 화면 표시
            if (ShowTitleScreen())
            {
                // 플레이어 초기 위치 설정
                int playerX = Console.WindowWidth / 2;
                int playerY = Console.WindowHeight - 2;

                // 별들을 저장할 리스트
                List<GameObject> stars = new List<GameObject>();
                Random random = new Random();

                // 초기 별 생성 (화면의 1/10 정도를 별로 채움)
                for (int i = 0; i < Console.WindowWidth * Console.WindowHeight / 10; i++)
                {
                    stars.Add(new GameObject
                    {
                        X = random.Next(0, Console.WindowWidth),
                        Y = random.Next(0, Console.WindowHeight),
                        Character = '*', // 별 모양 문자
                        Color = ConsoleColor.DarkGray // 어두운 회색 별
                    });
                }

                while (true)
                {
                    // 매 프레임마다 화면을 지우고 다시 그리기 (깜빡임을 줄이기 위해 최적화 필요)
                    Console.Clear();

                    // 별 그리기
                    foreach (var star in stars)
                    {
                        // 별의 위치가 화면 안에 있을 때만 그립니다.
                        if (star.X >= 0 && star.X < Console.WindowWidth && star.Y >= 0 && star.Y < Console.WindowHeight)
                        {
                            Console.SetCursorPosition(star.X, star.Y);
                            Console.ForegroundColor = star.Color;
                            Console.Write(star.Character);
                        }
                    }

                    // 플레이어 그리기
                    Console.SetCursorPosition(playerX, playerY);
                    Console.ForegroundColor = ConsoleColor.Yellow; // 플레이어는 밝은 노란색으로
                    Console.Write("▲");

                    // 사용자 입력 처리
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.LeftArrow && playerX > 0)
                        {
                            playerX--;
                        }
                        else if (key == ConsoleKey.RightArrow && playerX < Console.WindowWidth - 1)
                        {
                            playerX++;
                        }
                        else if (key == ConsoleKey.Escape) // ESC 키를 누르면 게임 종료
                        {
                            break;
                        }
                    }

                    // 게임 속도 조절
                    Thread.Sleep(50);
                }
            }

            // 게임 종료 시 콘솔 초기 설정 복원 (선택 사항)
            Console.ResetColor();
            Console.CursorVisible = true;
        }

        /// <summary>
        /// 게임 타이틀 화면을 표시하고 사용자 입력을 처리합니다.
        /// </summary>
        /// <returns>사용자가 '시작'을 선택하면 true, '종료'를 선택하면 false를 반환합니다.</returns>
        static bool ShowTitleScreen()
        {
            // 게임 제목을 ASCII 아트로 표현합니다.
            string[] gameTitleLines = {
                "  SSSSSSS TTTTTTTT   AAAAA  RRRRRRR",
                "  SS         TT     AA   AA RR   RR",
                "  SSSSSSS    TT     AAAAAAA RRRRRR",
                "       SS    TT     AA   AA RR  RR",
                "  SSSSSSS    TT     AA   AA RR   RR",
                "",
                "  GGGGGGG  AAAAA  LL       AAAAA  XX    XX YY    YY",
                " GG       AA   AA LL       AA   AA  XX  XX   YY  YY",
                " GG  GGGG AAAAAAA LL       AAAAAAA   XXXX     YYYY",
                " GG    GG AA   AA LL       AA   AA  XX  XX    YY",
                "  GGGGGGG AA   AA LLLLLLL  AA   AA XX    XX   YY"
            };

            string[] menuItems = { "게임 시작", "게임 종료" };
            int selectedIndex = 0; // 선택된 메뉴 항목의 인덱스

            // 타이틀 화면을 위한 별들을 저장할 리스트
            List<GameObject> titleStars = new List<GameObject>();
            Random random = new Random();

            // 타이틀 화면에 표시될 초기 별 생성 (화면의 1/5 정도를 별로 채움)
            for (int i = 0; i < Console.WindowWidth * Console.WindowHeight / 5; i++)
            {
                titleStars.Add(new GameObject
                {
                    X = random.Next(0, Console.WindowWidth),
                    Y = random.Next(0, Console.WindowHeight),
                    Character = '*', // 별 모양 문자
                    Color = (ConsoleColor)random.Next((int)ConsoleColor.DarkGray, (int)ConsoleColor.White + 1) // 다양한 회색 및 흰색 별
                });
            }

            int frameCounter = 0; // 타이틀 색상 깜빡임 효과를 위한 카운터

            while (true)
            {
                Console.Clear(); // 화면을 지웁니다.

                // 타이틀 화면의 별 그리기
                foreach (var star in titleStars)
                {
                    // 별의 위치가 화면 안에 있을 때만 그립니다.
                    if (star.X >= 0 && star.X < Console.WindowWidth && star.Y >= 0 && star.Y < Console.WindowHeight)
                    {
                        Console.SetCursorPosition(star.X, star.Y);
                        Console.ForegroundColor = star.Color;
                        Console.Write(star.Character);
                    }
                }

                // --- 제목 그리기 시작 ---
                // ASCII 아트 제목의 총 높이
                int titleHeight = gameTitleLines.Length;
                // 제목의 시작 Y 위치를 화면 중앙에 오도록 조정
                int titleStartY = (Console.WindowHeight / 2) - (titleHeight / 2) - 2; // 메뉴와의 간격을 위해 약간 더 위로 조정

                ConsoleColor[] pulseColors = { ConsoleColor.Cyan, ConsoleColor.Yellow, ConsoleColor.Green, ConsoleColor.White }; // 제목에 사용할 색상들
                // frameCounter를 사용하여 색상을 순환시킵니다. 5프레임마다 색상 변경 (50ms * 5 = 250ms 간격)
                Console.ForegroundColor = pulseColors[(frameCounter / 5) % pulseColors.Length];

                for (int i = 0; i < gameTitleLines.Length; i++)
                {
                    string currentLine = gameTitleLines[i];
                    // 가장 긴 줄을 기준으로 중앙 정렬
                    int titleX = (Console.WindowWidth / 2) - (gameTitleLines[2].Length / 2); // "GALAGA" 라인의 길이 사용
                    int titleY = titleStartY + i; // 각 줄의 Y 위치 조정

                    // 그림자 효과 그리기 (원본 제목보다 약간 어두운 색상으로 오프셋하여 그립니다)
                    if (titleY + 1 < Console.WindowHeight && titleX + 1 < Console.WindowWidth)
                    {
                        Console.SetCursorPosition(titleX + 1, titleY + 1); // 그림자 위치
                        Console.ForegroundColor = ConsoleColor.DarkBlue; // 그림자 색상
                        Console.Write(currentLine);
                    }

                    // 깜빡이는 메인 제목 그리기
                    if (titleY < Console.WindowHeight && titleX < Console.WindowWidth)
                    {
                        Console.ForegroundColor = pulseColors[(frameCounter / 5) % pulseColors.Length];
                        Console.SetCursorPosition(titleX, titleY); // 원본 제목 위치
                        Console.Write(currentLine);
                    }
                }
                // --- 제목 그리기 끝 ---

                // 메뉴 항목 표시
                for (int i = 0; i < menuItems.Length; i++)
                {
                    // 메뉴 항목의 Y 위치를 제목의 높이에 맞춰 조정
                    Console.SetCursorPosition((Console.WindowWidth / 2) - (menuItems[i].Length / 2), titleStartY + titleHeight + 1 + i); // 제목 아래에 여백 추가
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow; // 선택된 항목은 노란색
                        Console.WriteLine($"> {menuItems[i]} <");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White; // 그 외 항목은 흰색
                        Console.WriteLine($"  {menuItems[i]}  ");
                    }
                }

                // 타이틀 화면 속도 조절
                Thread.Sleep(50);
                frameCounter++; // 프레임 카운터 증가

                // 사용자 입력 대기
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true); // 입력된 키를 화면에 표시하지 않고 읽습니다.

                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.UpArrow:
                            selectedIndex = Math.Max(0, selectedIndex - 1);
                            break;
                        case ConsoleKey.DownArrow:
                            selectedIndex = Math.Min(menuItems.Length - 1, selectedIndex + 1);
                            break;
                        case ConsoleKey.Enter:
                            // '게임 시작'을 선택하면 true 반환
                            if (selectedIndex == 0)
                            {
                                return true;
                            }
                            // '게임 종료'를 선택하면 false 반환
                            else
                            {
                                return false;
                            }
                        case ConsoleKey.Escape:
                            return false; // ESC 키를 누르면 게임 종료
                    }
                }
            }
        }
    }
}
