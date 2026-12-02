namespace VisionInspector
{
    /// <summary>스캔한 바코드 종류</summary>
    public enum ScanKind { None, Piece, Color }

    /// <summary>바코드 한 개를 판별한 결과</summary>
    public class ScanParseResult
    {
        /// <summary>판별 결과 : None(등록 안 된 바코드) / Piece(피스, 2번 리딩) / Color(컬러, 1번 리딩)</summary>
        public ScanKind Kind = ScanKind.None;
        /// <summary>찍은 원본 (앞뒤 공백만 제거)</summary>
        public string Raw = "";
        /// <summary>포지션 (FRT LH / FRT RH / RR LH / RR RH)</summary>
        public string Pos = "";
        /// <summary>피스일 때 : 모델 키 (예 : 87731-P9CA0)</summary>
        public string Body = "";
        /// <summary>컬러일 때 : 컬러코드 (예 : YBM, A2B-2)</summary>
        public string Color = "";
    }

    /// <summary>
    /// 스캔 바코드 판별 규칙.
    /// 검사 화면(fmInspect.SCAN_vReceive)과 스캔 테스트 화면(fmScanTest)이 같이 사용한다.
    /// → 바코드 규칙을 고칠 때는 여기 한 곳만 고치면 된다.
    /// </summary>
    public static class cScanRule
    {
        public static ScanParseResult Parse(string obj)
        {
            ScanParseResult r = new ScanParseResult();
            obj = (obj ?? "").Trim();                  // 앞뒤 공백 제거
            string key = obj.Replace("-", "");         // 피스 비교용 : 하이픈 뺀 값 (하이픈 유무 상관없이 인식)
            r.Raw = obj;

            //FRT LH 피스 (2번 리딩)
            if (key == "87725P9CA0YEO")
            {
                r.Kind = ScanKind.Piece; r.Pos = "FRT LH"; r.Body = "87721-P9CA0";
            }
            else if (key == "87725P9CA0TC5" || key == "87725P9CB0TC5")   // 체크시트 값(P9CA0TC5) + 기존 값(P9CB0TC5)
            {
                r.Kind = ScanKind.Piece; r.Pos = "FRT LH"; r.Body = "87721-P9CB0";
            }
            //FRT LH 컬러 (1번 리딩) : 앞부분만 하이픈 유무 상관없이, 뒤쪽(-2/-5 등)은 찍힌 그대로
            else if (obj.Contains("87723-P9CA0") || obj.Contains("87723P9CA0"))
            {
                r.Kind = ScanKind.Color; r.Pos = "FRT LH"; r.Color = obj.Replace("87723-P9CA0", "").Replace("87723P9CA0", "");
            }
            //FRT RH 피스 (2번 리딩)
            else if (key == "87726P9CA0YEO")
            {
                r.Kind = ScanKind.Piece; r.Pos = "FRT RH"; r.Body = "87722-P9CA0";
            }
            else if (key == "87726P9CA0TC5" || key == "87726P9CB0TC5")   // 체크시트 값(P9CA0TC5) + 기존 값(P9CB0TC5)
            {
                r.Kind = ScanKind.Piece; r.Pos = "FRT RH"; r.Body = "87722-P9CB0";
            }
            //FRT RH 컬러 (1번 리딩) : 앞부분만 하이픈 유무 상관없이, 뒤쪽(-2/-5 등)은 찍힌 그대로
            else if (obj.Contains("87724-P9CA0") || obj.Contains("87724P9CA0"))
            {
                r.Kind = ScanKind.Color; r.Pos = "FRT RH"; r.Color = obj.Replace("87724-P9CA0", "").Replace("87724P9CA0", "");
            }
            //RR LH 피스 (2번 리딩)
            else if (key == "87735P9CA0YEO")
            {
                r.Kind = ScanKind.Piece; r.Pos = "RR LH"; r.Body = "87731-P9CA0";
            }
            else if (key == "87735P9CA0TC5" || key == "87735P9CB0TC5")   // 체크시트 값(P9CA0TC5) + 기존 값(P9CB0TC5)
            {
                r.Kind = ScanKind.Piece; r.Pos = "RR LH"; r.Body = "87731-P9CB0";
            }
            //RR LH 컬러 (1번 리딩) : 앞부분만 하이픈 유무 상관없이, 뒤쪽(-2/-5 등)은 찍힌 그대로
            else if (obj.Contains("87733-P9CA0") || obj.Contains("87733P9CA0"))
            {
                r.Kind = ScanKind.Color; r.Pos = "RR LH"; r.Color = obj.Replace("87733-P9CA0", "").Replace("87733P9CA0", "");
            }
            //RR RH 피스 (2번 리딩)
            else if (key == "87736P9CA0YEO")
            {
                r.Kind = ScanKind.Piece; r.Pos = "RR RH"; r.Body = "87732-P9CA0";
            }
            else if (key == "87736P9CA0TC5" || key == "87736P9CB0TC5")   // 체크시트 값(P9CA0TC5) + 기존 값(P9CB0TC5)
            {
                r.Kind = ScanKind.Piece; r.Pos = "RR RH"; r.Body = "87732-P9CB0";
            }
            //RR RH 컬러 (1번 리딩) : 앞부분만 하이픈 유무 상관없이, 뒤쪽(-2/-5 등)은 찍힌 그대로
            else if (obj.Contains("87734-P9CA0") || obj.Contains("87734P9CA0"))
            {
                r.Kind = ScanKind.Color; r.Pos = "RR RH"; r.Color = obj.Replace("87734-P9CA0", "").Replace("87734P9CA0", "");
            }
            return r;
        }
    }
}
