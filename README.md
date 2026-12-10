Projekt serwera do zarzadania urzadzeniami smart. daje mozliwosc wlaczania, wylaczania ustawianie odpowiedniego oswitlenia,
Projekt jest nadal rozbudowywany o kolejne funkcjonalnisci 

Jak uruchomic: 
dotnet build 
dotnet run 

Testy: 
dotnet test

endpointy: 
/devices - zwraca liste dosteonych urzadzen 
/cos tam - zwraca wszsytkie properties publicznych klas niestatycznych

Decyzje Techniczne: 
Add singleton - obiekt ktory dostajemy sie nie zmienia wiec mozemy to wywolac raz w prograime
refleksja - bardziej pod aktualna nauke na studiach aby moc jednoczesnie tworyc projekt i przyswajac wiedze 

