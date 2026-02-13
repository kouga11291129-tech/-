public class MenuTutorialPageLogic
{
    private int _currentPageIndex = 0;
    private int _totalPages = 0;
    public MenuTutorialPageLogic(int totalPages)
    {
        _totalPages = totalPages;
        _currentPageIndex = 0;
    }

    public int CurrentPageIndex => _currentPageIndex;
    public enum AdvanceResult
    {
        SkipAnimation, 
        NextPage,      
        Finished
    }
    public AdvanceResult TryAdvance(bool isTyping)
    {
        // 1. 演出中なら「スキップ」を返す
        if (isTyping)
        {
            return AdvanceResult.SkipAnimation;
        }

        // 2. ページを進める
        _currentPageIndex++;

        // 3. 全ページ終わったか判定
        if (_currentPageIndex >= _totalPages)
        {
            return AdvanceResult.Finished;
        }

        // 4. まだあるなら次へ
        return AdvanceResult.NextPage;
    }
}