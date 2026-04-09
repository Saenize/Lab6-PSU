using System;
using System.Collections.Generic;
using System.Text;

internal class ColorRGB
{
    private protected byte _redChannel; 
    private protected byte _greenChannel;
    private protected byte _blueChannel;
    public ColorRGB()
    {
        _redChannel = 0;
        _greenChannel = 0;
        _blueChannel = 0;
    }
    public ColorRGB(byte redChannel, byte greenChannel, byte blueChannel)
    {
        _redChannel = redChannel;
        _greenChannel = greenChannel;
        _blueChannel = blueChannel;
    }
    public ColorRGB(ColorRGB color)
    {
        _redChannel = color._redChannel;
        _greenChannel = color._greenChannel;
        _blueChannel = color._blueChannel;
    }
    public byte Red
    {
        get 
        { 
            return _redChannel; 
        }
    }
    public byte Green
    {
        get 
        { 
            return _greenChannel; 
        }
    }
    public byte Blue
    {
        get 
        { 
            return _blueChannel; 
        }
    }
    public byte GetMinChannel()
    {
        return Math.Min(Math.Min(_redChannel, _greenChannel), _blueChannel);
    }
    public override string ToString()
    {
        return $"RED: {_redChannel} GREEN: {_greenChannel} BLUE: {_blueChannel}";
    }
}
