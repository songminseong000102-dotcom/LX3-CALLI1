using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace VisionInspector
{
    using static MAIN;

    /// <summary>
    /// 스캔 테스트 화면.
    /// 1번 리딩(컬러) / 2번 리딩(피스) 바코드를 각각 받아서 판별 결과와 DB 모델 조회 결과를 보여주고,
    /// [출력하기] 로 라벨을 출력해 본다.
    /// - 바코드 판별은 실제 검사와 같은 cScanRule.Parse() 를 사용한다.
    /// - 출력은 CALLI1 이면 피스 바코드 그대로, 아니면 기존 ALC 라벨(DoPrint).
    /// - 이 화면이 열려 있는 동안 검사 화면은 스캔을 받지 않는다. (MAIN.ScanTestMode)
    /// </summary>
    public partial class fmScanTest : Form
    {
        ScanParseResult Read1 = null;   // 1번 리딩(컬러) 판별 결과
        ScanParseResult Read2 = null;   // 2번 리딩(피스) 판별 결과
        DataRow ModelRow = null;        // DB mModel 조회 결과

        public fmScanTest()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScanTestMode = true;                                 // 검사 화면 스캔 처리 중지
            if (SCAN != null) SCAN.vReceive += SCAN_vReceive;    // 스캐너(COM) 데이터를 이 화면으로 받음

#if CALLI1
            string mode = "출력 : CALLI1 (2번 리딩 피스 바코드 그대로)";
#else
            string mode = "출력 : 기본 (DB 모델 ALC 라벨)";
#endif
            string scanner = (SCAN != null && SCAN.ISOPEN) ? "연결" : "미연결(키보드 입력 + Enter)";
            string printer = BPrint.ISOPEN ? "연결" : "미연결";
            lbMode.Text = $"{mode}   |   스캐너 : {scanner}   |   프린터 : {printer}";
            ClearAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (SCAN != null) SCAN.vReceive -= SCAN_vReceive;
            ScanTestMode = false;                                // 검사 화면 스캔 처리 재개
            base.OnFormClosed(e);
        }

        /// <summary>
        /// 스캐너(COM) 수신.
        /// 커서가 있는 칸에 넣는다. 커서가 없으면 빈 칸부터 채우고, 둘 다 차 있으면 새로 시작(1번 칸부터).
        /// </summary>
        private void SCAN_vReceive(string data)
        {
            this.UI(() =>
            {
                TextBox target;
                if (txRead1.Focused) target = txRead1;
                else if (txRead2.Focused) target = txRead2;
                else if (txRead1.Text == "") target = txRead1;
                else if (txRead2.Text == "") target = txRead2;
                else
                {
                    ClearAll();
                    target = txRead1;
                }
                target.Text = data.Trim();
                Apply(target);
            });
        }

        /// <summary>키보드로 입력하고 Enter 를 누르면 판별</summary>
        private void txRead_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Apply((TextBox)sender);
        }

        /// <summary>칸 하나를 판별하고 다음 칸으로 커서 이동</summary>
        private void Apply(TextBox tb)
        {
            if (tb == txRead1)
            {
                Read1 = Check(txRead1.Text, ScanKind.Color, lbRead1Ret);
                txRead2.Focus();
            }
            else
            {
                Read2 = Check(txRead2.Text, ScanKind.Piece, lbRead2Ret);
                btPrint.Focus();
            }
            UpdateModel();
        }

        /// <summary>바코드 판별 (실제 검사와 같은 규칙) 결과를 칸 아래에 표시</summary>
        private ScanParseResult Check(string text, ScanKind expect, Label lb)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                lb.Text = "";
                return null;
            }
            ScanParseResult r = cScanRule.Parse(text);
            string slot = expect == ScanKind.Color ? "컬러" : "피스";

            if (r.Kind == ScanKind.None)
            {
                lb.Text = "[NG] 등록되지 않은 바코드 → 실제 검사에서도 무시됨";
                lb.ForeColor = Color.Red;
            }
            else if (r.Kind != expect)
            {
                string got = r.Kind == ScanKind.Color ? "컬러" : "피스";
                lb.Text = $"[NG] {slot} 칸인데 {r.Pos} {got} 바코드입니다";
                lb.ForeColor = Color.Red;
            }
            else if (r.Kind == ScanKind.Color)
            {
                lb.Text = $"[OK] {r.Pos} 컬러  →  컬러코드 : {r.Color}";
                lb.ForeColor = Color.Green;
            }
            else
            {
                lb.Text = $"[OK] {r.Pos} 피스  →  모델 키 : {r.Body}";
                lb.ForeColor = Color.Green;
            }
            return r;
        }

        /// <summary>컬러 + 피스가 둘 다 맞으면 실제 검사와 같은 방식으로 모델 키를 만들어 DB 조회</summary>
        private void UpdateModel()
        {
            ModelRow = null;
            bool ok1 = Read1 != null && Read1.Kind == ScanKind.Color;
            bool ok2 = Read2 != null && Read2.Kind == ScanKind.Piece;
            if (!ok1 || !ok2)
            {
                lbResult.Text = "1번 리딩(컬러)과 2번 리딩(피스)이 모두 [OK] 이면 모델을 조회합니다.";
                lbResult.ForeColor = Color.Black;
                return;
            }

            string model = Read2.Body + Read1.Color;          // 실제 검사와 같은 조합 (ScanBody + ScanColor)
            string posWarn = Read1.Pos != Read2.Pos
                ? $"\n※ 포지션 불일치 : 컬러 {Read1.Pos} / 피스 {Read2.Pos}  (실제 검사에서는 막지 않음)"
                : "";

            try
            {
                DataTable dt = SQL.GetModelInfo(model);
                if (dt == null)
                {
                    lbResult.Text = $"조회 품번 : {model}\n[NG] DB 조회 실패 (DB 연결 확인)" + posWarn;
                    lbResult.ForeColor = Color.Red;
                    return;
                }
                if (dt.Rows.Count == 0)
                {
                    lbResult.Text = $"조회 품번 : {model}\n[NG] DB mModel 에 없음 → 실제 검사에서는 모델 변경 안 됨 (사양 없음)" + posWarn;
                    lbResult.ForeColor = Color.Red;
                    return;
                }
                ModelRow = dt.Rows[0];
                lbResult.Text = $"조회 품번 : {model}\n[OK] DB 있음 → PartNo : {ModelRow["PartNo"]}   ALC : {ModelRow["ALC"]}   사양 : {ModelRow["DOM"]}   POSITION : {ModelRow["POSITION"]}" + posWarn;
                lbResult.ForeColor = posWarn == "" ? Color.Green : Color.DarkOrange;
            }
            catch (Exception ex)
            {
                lbResult.Text = $"조회 품번 : {model}\n[NG] DB 조회 오류 : {ex.Message}";
                lbResult.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// 출력하기.
        /// CALLI1 : 2번 리딩(피스) 바코드를 그대로 출력.
        /// 기본   : DB 모델의 ALC 라벨 출력 (시리얼은 TEST).
        /// </summary>
        private void btPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string zpl;
#if CALLI1
                if (Read2 == null || Read2.Kind != ScanKind.Piece)
                {
                    MessageBox.Show(this, "2번 리딩(피스) 바코드가 [OK] 가 아니라서 출력할 수 없습니다.", "출력");
                    return;
                }
                zpl = BPrint.DoPrintPiece(Read2.Raw);
#else
                if (ModelRow == null)
                {
                    MessageBox.Show(this, "DB 에서 모델을 찾지 못해 출력할 수 없습니다.\n(기본 출력은 DB 모델의 ALC 를 사용합니다)", "출력");
                    return;
                }
                zpl = BPrint.DoPrint(ModelRow["ALC"].ToString(), "TEST", ModelRow["PartNo"].ToString(),
                                     ModelRow["DOM"].ToString(), ModelRow["POSITION"].ToString());
#endif
                string head = BPrint.ISOPEN
                    ? $"[{DateTime.Now:HH:mm:ss}] 프린터로 전송함"
                    : $"[{DateTime.Now:HH:mm:ss}] ※ 프린터 미연결 - 실제 출력 안 됨 (아래는 전송될 ZPL)";
                txZpl.Text = head + "\r\n" + zpl;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "출력 오류");
            }
        }

        private void btClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearAll()
        {
            Read1 = null;
            Read2 = null;
            ModelRow = null;
            txRead1.Text = "";
            txRead2.Text = "";
            lbRead1Ret.Text = "";
            lbRead2Ret.Text = "";
            lbResult.Text = "1번 리딩(컬러)과 2번 리딩(피스)이 모두 [OK] 이면 모델을 조회합니다.";
            lbResult.ForeColor = Color.Black;
            txZpl.Text = "";
            ActiveControl = txRead1;     // 화면이 뜨기 전에도 커서가 1번 칸에 가도록
            txRead1.Focus();
        }
    }
}
