// SPDX-License-Identifier: MIT
// SPDX-FileCopyrightText: 2026 MizunagiKB <mizukb@live.jp>
using Godot;


#pragma warning disable CA1050


public partial class GDCubismMotionQueueEntryHandleCS
{
    public enum HandleError : long
    {
        OK = 0,
        FAILED = 1
    }

    protected GodotObject InternalObject = null;

    // ------------------------------------------------------------ Property(s)

    public HandleError Error
    {
        get { return (HandleError)(int)this.InternalObject.Call("get_error"); }
    }

    // -------------------------------------------------------------- Method(s)

    public GDCubismMotionQueueEntryHandleCS(GodotObject o)
    {
        this.InternalObject = o;
    }

    public GodotObject GetInternalObject()
    {
        return this.InternalObject;
    }

    // -------------------------------------------------------------- Signal(s)
}
