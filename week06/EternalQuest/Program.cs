// user CultureInfo.InvariantCulture to allow points to use standard computer format to save and display
//      regardless of different countries formatting

// employed Encode and Decode to allow "|" to be used as string separator.  Allow "|" to
//      be used inside goal and goal detail

// built in some exception to avoid invalid entries

// When an event is recorded, a low tone sound is heard
// When a goal is completed, a short applause sound is heard

var manager = new GoalManager();
manager.Start();
