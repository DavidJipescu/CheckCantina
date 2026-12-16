namespace ObservablePattern;

public class InputLogObservable : Observable<string>
{
    // Putem aici sa facem si alte computatii daca e nevoie
    public void Log(string value) => OnAction(value);
}