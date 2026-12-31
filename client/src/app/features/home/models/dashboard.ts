import { CurrentlyPlaying } from './currently-playing';
import { RecentReview } from './recent-review';

export type Dashboard = {
    backlogTotalCount: number;
    backlogActiveCount: number;
    currentlyPlayingCount: number;
    completedCount: number;
    reviewCount: number;
    averageRating: number | null;
    estTimeToBeatBacklog: number;
    loggedHours: number;
    currentlyPlaying: CurrentlyPlaying[];
    recentReviews: RecentReview[];
}