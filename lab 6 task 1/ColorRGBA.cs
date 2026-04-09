using System;
using System.Collections.Generic;
using System.Text;

internal class ColorRGBA : ColorRGB
{
    private byte _alphaChannel;
    public ColorRGBA()
    {
        _alphaChannel = 0;
    }
    public ColorRGBA(byte redChannel, byte greenChannel, byte blueChannel, byte alphaChannel) : base(redChannel, greenChannel, blueChannel)
    {
        _alphaChannel = alphaChannel;
    }
    public ColorRGBA(ColorRGBA color)
    {
        _redChannel = color._redChannel;
        _greenChannel = color._greenChannel;
        _blueChannel = color._blueChannel;
        _alphaChannel = color._alphaChannel;
    }
    public byte Alpha
    {
        get
        {
            return _alphaChannel;
        }
    }
    public void ScaleBrightness(float percent)
    {
        if (percent < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Значение должно быть >= 0");
        }
        _alphaChannel = (byte)Math.Clamp((100 + percent) * _alphaChannel / 100, 0, 255);
    }
    public void ShrinkBrightness(float percent)
    {
        if (percent < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Значение должно быть >= 0");
        }
        _alphaChannel = (byte)Math.Clamp((100 - percent) * _alphaChannel / 100, 0, 255);

    }
    public override string ToString()
    {
        return $"RED: {_redChannel} GREEN: {_greenChannel} BLUE: {_blueChannel} ALPHA: {_alphaChannel}";
    }
}
