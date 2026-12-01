//using Google.Play.Review;
//using UnityEngine;

//public class InAppReviewManager : MonoBehaviour
//{
//    // Create instance of ReviewManager
//    private ReviewManager _reviewManager;

//    private void Start()
//    {
//        try
//        {
//            RequestReview();
//        }
//        catch { }
//    }

//    public void RequestReview()
//    {
//        var reviewManager = new ReviewManager();

//        // start preloading the review prompt in the background
//        var playReviewInfoAsyncOperation = reviewManager.RequestReviewFlow();
//        Debug.Log("Request Rerview");
//        // define a callback after the preloading is done
//        playReviewInfoAsyncOperation.Completed += playReviewInfoAsync =>
//        {
//            if (playReviewInfoAsync.Error == ReviewErrorCode.NoError)
//            {
//                // display the review prompt
//                var playReviewInfo = playReviewInfoAsync.GetResult();
//                reviewManager.LaunchReviewFlow(playReviewInfo);
//                Debug.Log("Launch Rerview");
//            }
//            else
//            {
//                // handle error when loading review prompt
//            }
//        };
//    }
//}