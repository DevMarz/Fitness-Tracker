INSERT INTO tblActivities (UserID, ActivityType, Duration,
Distance,Calories, Sets, Repititions, PosesCompleted,
ElevationGain, ActivityDate)
VALUES (3, 'Running', 2, 1, 1, 1, 1,1,1, GETDATE());

INSERT INTO tblActivities (UserID, ActivityType, Duration,
Distance,Calories, Sets, Repititions, PosesCompleted,
ElevationGain, ActivityDate)
VALUES (2, 'Jumping', 2, 1, 1, 1, 1,1,1, GETDATE());

SELECT * From tblActivities
