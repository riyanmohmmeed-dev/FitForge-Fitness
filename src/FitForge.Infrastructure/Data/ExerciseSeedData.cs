using FitForge.Core.Entities;
using FitForge.Core.Enums;

namespace FitForge.Infrastructure.Data;

/// <summary>Beginner to master exercise dataset for bodybuilder-style training.</summary>
public static class ExerciseSeedData
{
    public static List<Exercise> GetAll()
    {
        var list = new List<Exercise>();
        int order = 0;

        // Chest: beginner → master
        Add(list, ref order, "Push-Ups", BodyPart.Chest, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 10-15 reps", false, false);
        Add(list, ref order, "Incline Push-Ups", BodyPart.Chest, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Dumbbell Chest Fly", BodyPart.Chest, "Dumbbells", DifficultyLevel.Beginner, "3 sets × 12 reps", false, false);
        Add(list, ref order, "Machine Chest Press", BodyPart.Chest, "Machine", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Pec Deck Fly", BodyPart.Chest, "Machine", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Barbell Bench Press", BodyPart.Chest, "Barbell", DifficultyLevel.Intermediate, "4 sets × 6-10 reps", false, false);
        Add(list, ref order, "Incline Dumbbell Press", BodyPart.Chest, "Dumbbells", DifficultyLevel.Intermediate, "4 sets × 8-12 reps", true, false);
        Add(list, ref order, "Cable Flyes (High to Low)", BodyPart.Chest, "Cable", DifficultyLevel.Intermediate, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Dips (Chest Focus)", BodyPart.Chest, "Bodyweight", DifficultyLevel.Intermediate, "3 sets × 8-12 reps", true, false);
        Add(list, ref order, "Decline Barbell Bench", BodyPart.Chest, "Barbell", DifficultyLevel.Advanced, "4 sets × 6-10 reps", true, false);
        Add(list, ref order, "Guillotine Press", BodyPart.Chest, "Barbell", DifficultyLevel.Advanced, "3 sets × 8-10 reps", true, true);
        Add(list, ref order, "Weighted Dip", BodyPart.Chest, "Bodyweight", DifficultyLevel.Advanced, "4 sets × 6-10 reps", true, true);
        Add(list, ref order, "Pause Bench Press", BodyPart.Chest, "Barbell", DifficultyLevel.Master, "5 sets × 3-6 reps", true, true);
        Add(list, ref order, "Spoto Press", BodyPart.Chest, "Barbell", DifficultyLevel.Master, "4 sets × 5-8 reps", false, true);

        // Back
        Add(list, ref order, "Lat Pulldown", BodyPart.Back, "Cable/Machine", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Seated Cable Row", BodyPart.Back, "Cable", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Machine Row", BodyPart.Back, "Machine", DifficultyLevel.Beginner, "3 sets × 12 reps", false, false);
        Add(list, ref order, "Back Extension", BodyPart.Back, "Machine", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Straight-Arm Pulldown", BodyPart.Back, "Cable", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Barbell Row", BodyPart.Back, "Barbell", DifficultyLevel.Intermediate, "4 sets × 6-10 reps", false, false);
        Add(list, ref order, "Pull-Ups", BodyPart.Back, "Bodyweight", DifficultyLevel.Intermediate, "3 sets × 6-10 reps", true, false);
        Add(list, ref order, "T-Bar Row", BodyPart.Back, "Barbell", DifficultyLevel.Intermediate, "4 sets × 8-10 reps", true, false);
        Add(list, ref order, "Single-Arm Dumbbell Row", BodyPart.Back, "Dumbbell", DifficultyLevel.Intermediate, "4 sets × 8-12 reps", false, false);
        Add(list, ref order, "Deadlift", BodyPart.Back, "Barbell", DifficultyLevel.Advanced, "4 sets × 5-8 reps", true, false);
        Add(list, ref order, "Rack Pull", BodyPart.Back, "Barbell", DifficultyLevel.Advanced, "4 sets × 5-8 reps", true, true);
        Add(list, ref order, "Wide-Grip Pull-Up", BodyPart.Back, "Bodyweight", DifficultyLevel.Advanced, "4 sets × 6-10 reps", true, true);
        Add(list, ref order, "Deficit Deadlift", BodyPart.Back, "Barbell", DifficultyLevel.Master, "4 sets × 3-6 reps", true, true);
        Add(list, ref order, "Pendlay Row", BodyPart.Back, "Barbell", DifficultyLevel.Master, "4 sets × 5-8 reps", false, true);

        // Legs
        Add(list, ref order, "Bodyweight Squat", BodyPart.Legs, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Leg Press", BodyPart.Legs, "Machine", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Leg Extension", BodyPart.Legs, "Machine", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Lying Leg Curl", BodyPart.Legs, "Machine", DifficultyLevel.Beginner, "3 sets × 12 reps", false, false);
        Add(list, ref order, "Calf Raises (Standing)", BodyPart.Legs, "Machine", DifficultyLevel.Beginner, "3 sets × 15-20 reps", false, false);
        Add(list, ref order, "Goblet Squat", BodyPart.Legs, "Dumbbell", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Barbell Back Squat", BodyPart.Legs, "Barbell", DifficultyLevel.Intermediate, "4 sets × 6-10 reps", false, false);
        Add(list, ref order, "Romanian Deadlift", BodyPart.Legs, "Barbell", DifficultyLevel.Intermediate, "4 sets × 8-10 reps", true, false);
        Add(list, ref order, "Walking Lunge", BodyPart.Legs, "Dumbbells", DifficultyLevel.Intermediate, "3 sets × 10 each leg", false, false);
        Add(list, ref order, "Bulgarian Split Squat", BodyPart.Legs, "Dumbbells", DifficultyLevel.Intermediate, "3 sets × 8-10 each", true, false);
        Add(list, ref order, "Front Squat", BodyPart.Legs, "Barbell", DifficultyLevel.Advanced, "4 sets × 6-8 reps", true, false);
        Add(list, ref order, "Hack Squat", BodyPart.Legs, "Machine", DifficultyLevel.Advanced, "4 sets × 8-10 reps", true, true);
        Add(list, ref order, "Stiff-Leg Deadlift", BodyPart.Legs, "Barbell", DifficultyLevel.Advanced, "4 sets × 8-10 reps", true, true);
        Add(list, ref order, "Pause Squat", BodyPart.Legs, "Barbell", DifficultyLevel.Master, "4 sets × 4-6 reps", true, true);
        Add(list, ref order, "Box Squat", BodyPart.Legs, "Barbell", DifficultyLevel.Master, "4 sets × 5-8 reps", false, true);

        // Shoulders
        Add(list, ref order, "Dumbbell Shoulder Press", BodyPart.Shoulders, "Dumbbells", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Lateral Raise", BodyPart.Shoulders, "Dumbbells", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Front Raise", BodyPart.Shoulders, "Dumbbells", DifficultyLevel.Beginner, "3 sets × 12 reps", false, false);
        Add(list, ref order, "Machine Shoulder Press", BodyPart.Shoulders, "Machine", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Face Pull", BodyPart.Shoulders, "Cable", DifficultyLevel.Beginner, "3 sets × 15-20 reps", false, false);
        Add(list, ref order, "Barbell Overhead Press", BodyPart.Shoulders, "Barbell", DifficultyLevel.Intermediate, "4 sets × 6-10 reps", false, false);
        Add(list, ref order, "Arnold Press", BodyPart.Shoulders, "Dumbbells", DifficultyLevel.Intermediate, "3 sets × 10-12 reps", true, false);
        Add(list, ref order, "Cable Lateral Raise", BodyPart.Shoulders, "Cable", DifficultyLevel.Intermediate, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Upright Row", BodyPart.Shoulders, "Barbell", DifficultyLevel.Intermediate, "3 sets × 8-12 reps", false, false);
        Add(list, ref order, "Push Press", BodyPart.Shoulders, "Barbell", DifficultyLevel.Advanced, "4 sets × 5-8 reps", true, false);
        Add(list, ref order, "Shrugs (Barbell)", BodyPart.Shoulders, "Barbell", DifficultyLevel.Advanced, "4 sets × 10-12 reps", true, true);
        Add(list, ref order, "Behind-Neck Press", BodyPart.Shoulders, "Barbell", DifficultyLevel.Advanced, "3 sets × 8-10 reps", true, true);
        Add(list, ref order, "Landmine Press", BodyPart.Shoulders, "Barbell", DifficultyLevel.Master, "4 sets × 6-10 reps", false, true);
        Add(list, ref order, "Bradford Press", BodyPart.Shoulders, "Barbell", DifficultyLevel.Master, "3 sets × 8-10 reps", false, true);

        // Arms
        Add(list, ref order, "Barbell Bicep Curl", BodyPart.Arms, "Barbell", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Tricep Pushdown", BodyPart.Arms, "Cable", DifficultyLevel.Beginner, "3 sets × 12-15 reps", false, false);
        Add(list, ref order, "Hammer Curl", BodyPart.Arms, "Dumbbells", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Overhead Tricep Extension", BodyPart.Arms, "Dumbbell", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Preacher Curl", BodyPart.Arms, "Barbell", DifficultyLevel.Beginner, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Close-Grip Bench Press", BodyPart.Arms, "Barbell", DifficultyLevel.Intermediate, "4 sets × 8-10 reps", false, false);
        Add(list, ref order, "Skull Crushers", BodyPart.Arms, "Barbell", DifficultyLevel.Intermediate, "3 sets × 8-12 reps", true, false);
        Add(list, ref order, "Incline Dumbbell Curl", BodyPart.Arms, "Dumbbells", DifficultyLevel.Intermediate, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Dips (Tricep)", BodyPart.Arms, "Bodyweight", DifficultyLevel.Intermediate, "3 sets × 8-12 reps", true, false);
        Add(list, ref order, "Concentration Curl", BodyPart.Arms, "Dumbbell", DifficultyLevel.Intermediate, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "JM Press", BodyPart.Arms, "Barbell", DifficultyLevel.Advanced, "3 sets × 8-10 reps", true, true);
        Add(list, ref order, "Spider Curl", BodyPart.Arms, "Barbell", DifficultyLevel.Advanced, "3 sets × 10-12 reps", true, true);
        Add(list, ref order, "Weighted Pull-Up (Bicep)", BodyPart.Arms, "Bodyweight", DifficultyLevel.Advanced, "4 sets × 6-10 reps", true, true);
        Add(list, ref order, "Floor Press (Close-Grip)", BodyPart.Arms, "Barbell", DifficultyLevel.Master, "4 sets × 5-8 reps", false, true);
        Add(list, ref order, "21s (Curls)", BodyPart.Arms, "Barbell", DifficultyLevel.Master, "3 sets × 21 reps", false, true);

        // Core
        Add(list, ref order, "Plank", BodyPart.Core, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 30-60 sec", false, false);
        Add(list, ref order, "Dead Bug", BodyPart.Core, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 10 each", false, false);
        Add(list, ref order, "Crunches", BodyPart.Core, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 15-20 reps", false, false);
        Add(list, ref order, "Bicycle Crunches", BodyPart.Core, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 15 each", false, false);
        Add(list, ref order, "Bird Dog", BodyPart.Core, "Bodyweight", DifficultyLevel.Beginner, "3 sets × 10 each", false, false);
        Add(list, ref order, "Russian Twist", BodyPart.Core, "Bodyweight/Weight", DifficultyLevel.Intermediate, "3 sets × 15-20 reps", false, false);
        Add(list, ref order, "Hanging Knee Raise", BodyPart.Core, "Pull-up bar", DifficultyLevel.Intermediate, "3 sets × 10-15 reps", true, false);
        Add(list, ref order, "Ab Wheel Rollout", BodyPart.Core, "Ab wheel", DifficultyLevel.Intermediate, "3 sets × 10-12 reps", false, false);
        Add(list, ref order, "Mountain Climbers", BodyPart.Core, "Bodyweight", DifficultyLevel.Intermediate, "3 sets × 30 sec", false, false);
        Add(list, ref order, "Hanging Leg Raise", BodyPart.Core, "Pull-up bar", DifficultyLevel.Advanced, "3 sets × 10-15 reps", true, false);
        Add(list, ref order, "Dragon Flag", BodyPart.Core, "Bodyweight", DifficultyLevel.Advanced, "3 sets × 5-10 reps", true, true);
        Add(list, ref order, "Pallof Press", BodyPart.Core, "Cable/Band", DifficultyLevel.Advanced, "3 sets × 10 each", true, true);
        Add(list, ref order, "L-Sit", BodyPart.Core, "Bodyweight", DifficultyLevel.Master, "3 sets × 20-30 sec", false, true);
        Add(list, ref order, "Weighted Decline Sit-Up", BodyPart.Core, "Weight", DifficultyLevel.Master, "4 sets × 10-15 reps", false, true);

        return list;
    }

    static void Add(List<Exercise> list, ref int order, string name, BodyPart part, string equipment, DifficultyLevel difficulty, string setsReps, bool isPro, bool isElite)
    {
        list.Add(new Exercise
        {
            Id = Guid.NewGuid(),
            Name = name,
            BodyPart = part,
            Equipment = equipment,
            Difficulty = difficulty,
            SetsRepsTemplate = setsReps,
            Instructions = "Control the movement. Breathe out on exertion.",
            SortOrder = order++,
            IsProOnly = isPro,
            IsEliteOnly = isElite
        });
    }
}
