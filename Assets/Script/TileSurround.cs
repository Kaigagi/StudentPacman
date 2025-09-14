namespace Script
{
    /***
     * Store surrounding tiles
     */
    public class TileSurround
    {
        public int Top { get; private set; }
        public int Down { get; private set; }
        public int Left { get; private set; }
        public int Right { get; private set; }
        public int TopRight { get; private set; }
        public int TopLeft { get; private set; }
        public int DownRight { get; private set; }
        public int DownLeft { get; private set; }

        public TileSurround(int top, int down, int left, int right, int topRight, int topLeft, int downRight, int downLeft)
        {
            Top = top;
            Down = down;
            Left = left;
            Right = right;
            TopRight = topRight;
            TopLeft = topLeft;
            DownRight = downRight;
            DownLeft = downLeft;
        }
    }
}