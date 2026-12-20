using System;
using System.Collections.Generic;
using System.Text;

namespace WMAData
{
    public class PlayItem
    {
        // the start time
        public double startMs;
        // the duration time
        public double durationMs;

        public int sameTimeOrder;
        
        // the lower value is drawn first
        public int drawOrder; // the time doesn't matter

        public PlayItemPos pos = PlayItemPos.Undefined;
        public double posDistanceCm;
        public double lineWidthCm;
        // the value from [0..posCount-1]. In excel file it's usually written as 1,2,3.
        // but for consistency it's subtracted 1.
        public int posOther; 
        public int posCount;
        public double posOffsetXCm;
        public double posOffsetYCm;
        public double angleOfsRad; // offset angle in radians
        public double posDir = 1.0; // -1 - clockwise, 1 - counter-clockwise (default)

        public int imageId; // used only for ImageById
        public string imageName; // used only by ImageByName

        public PlayItemType itemType = PlayItemType.None;
        public double radiusCm;
        public double barLengthCm;
        public double barWidthCm;
        public double barTheta;
        public int regularPoints;
        public bool regularFilled;
        public double regularRotation;
        
        public double sizeCm; // width and height for either image or other shapes... other than circles... why not circles?

        public ColorFloat color;

        // used by PLayItemPos.Text
        public string fontName;
        public string text; 
        public int fontSizePx; // font size in godot pixels

        public string soundId; // extensions might not be needed

        // Condition of which to play the item.
        // it's usually used for sucess of failure feedback
        // audio and visual
        public PlayItemCond cond = PlayItemCond.None;

        // for NotifySx PlayItemType, the marker to send to the notifier
        public int markerValue;
        public Dictionary<PlayItemCond, int> markerByCond = null;

        // the list of keys that are excepted to be recieved
        // null or empty array - means, response keys are not implemented on the "per trial" state
        // .ReadReponse.
        public string[] responseKeys;
        // the list of keys that are considered to be correct results
        // if the list is not assigned, then the in-code determination is used
        // assigned at the time of .ReadReponse.
        public string[] correctKeys;

        public string feedBackSectCode;
        public string respondingToCode; // the secion to which we try to respond to

        // the message to be logged
        public string logMessage;

        // used for the TrialEnd as a reference for the report data
        public object auxdata;
    }

    public enum PlayItemPos
    { 
        Undefined,
        Center,
        NE, NW, SE, SW, 
        OneOfCount, // the position is defined by N out of Count. Where N=0 is NE position.


        // posOffsetXCm, posOffsetYCm are used
        // if posOffsetXCm >= 0 then it's offset from the left side towards the center
        // if posOffsetXCm <  0 then it's offset from the right side towards the center
        // if posOffsetYCm >= 0 then it's offset from the top towards the center
        // if posOffsetYCm <  0 then it's offset from the bottom towards the center
        CornerOffset,  

        Other,
    }


    public enum PlayItemType
    {
        None,
        CircleFilled, // radiusCm
        CircleHollow, // radiusCm
        Bar, // barLengthCm, barWidthCm, barTheta
        Plus, // barLengthCm, barWidthCm
        Star, // radiusCm
        RegularShape, // radiusCm, lineWidthCm, regularPoints, regularFilled, regularRotation
        ImageById,
        ImageByName,
        Sound,
        Text, // draw text, centered at the pos

        TrialStart, // does nothing, only debugging
        TrialEnd, // does nothing, only debugging
        SectionStart, // does nothing, only debugging
        ReadResponse, // the time when the response is expected, and the possible keys
        CheckResponse, // check the response (for the following condition feedback)

        CustomEvent, // custom event for anything else.

        WaitForMouse, // mouse click
        WaitForInput, // key or mouse click

        // Used for IAsyncExperimentNotifier
        NotifyStart,
        NotifyS1,
        NotifyS2,
        NotifyS3,
        NotifyS4,
        NotifyPrepForMarker,
        NotifyPrepForMarkerByCond,

        NotifyFeedbackCorrect,
        NotifyFeedbackIncorrect,
        NotifyFeedbackOmit,
        // a conditional ui notifier
        NotifyCondUI, 
    }

    public enum PlayItemCond
    {
        None,

        // items to draw, for the correct answer
        Correct,

        // items to draw, for the incorrect answer
        Incorrect,

        // items to draw, if no correct answer is given (during feedback stage)
        Ommission,

        // items to draw, when paused. If none specified
        // when the last state is drawn
        // Item's duration is ignored as pause is timeless
        Paused,

        // After pause. it's 2 second delay showing the stuff
        PostPause
    }
}
