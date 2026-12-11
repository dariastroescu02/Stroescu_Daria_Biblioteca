## 1. Intrebarea

9, Ce model de embeddings, cu sau fara prefixe? Masura e recall-ul.

Am cautat primele 30 de intrebari din eval_regulament.json in regulament.md, impartit pe sectiuni, adica 13 fragmente. O intrebare e gasita daca sectiunea asteptata iese in primele k fragmente. Am calculat recall pentru k = 1, 3 si 5 si MRR, ca sa vad si pe ce loc iese sectiunea buna.

Configuratiile:

* C1: embeddinggemma fara prefixe, asa cum era aplicatia la I8 (referinta)
* C2: embeddinggemma cu prefixele modelului, `task: search result | query: ` la intrebare si `title: <titlul sectiunii> | text: ` la fragment
* C3: nomic-embed-text cu prefixele lui, `search_query: ` la intrebare si `search_document: ` la fragment

Programul e in Biblioteca.Experiment si se ruleaza cu `dotnet run`, cu Ollama pornit.

## 2. Rezultatele

|Configuratia|Rezultate|
|-|-|
|C1|embeddinggemma, fara prefixe, dim 768: recall@1 = 0.867, recall@3 = 0.933, recall@5 = 0.967, MRR = 0.911|
|C2|embeddinggemma, cu prefixe, dim 768: recall@1 = 0.867, recall@3 = 0.967, recall@5 = 0.967, MRR = 0.914|
|C3|nomic-embed-text, cu prefixe, dim 768: recall@1 = 0.667, recall@3 = 0.867, recall@5 = 0.900, MRR = 0.789|

Am rulat de doua ori si au iesit aceleasi cifre.

La toate trei pica intrebarea 12, "Pot cere o carte care e imprumutata de altcineva?". Sectiunea Rezervari iese abia pe locul 11 sau 12. In ea nu scrie nicaieri ca rezervarea e pentru o carte luata de altcineva, deci intrebarea si textul nu au aproape nimic in comun.

## 3. Concluzia si implementarea

* Configuratia aleasa: C2 · de ce: cu prefixe embeddinggemma gaseste in primele 3 fragmente 29 de intrebari din 30, fata de 28 fara prefixe. Pe primul loc sunt la egalitate, 26 din 30. Diferenta e de o singura intrebare, deci e mica, dar prefixele nu cer alt model, sunt doar doua texte puse in fata. nomic-embed-text a pierdut clar, doar 20 din 30 pe primul loc. De 7 ori a pus pe primul loc "1. Cine poate imprumuta", mai ales la intrebarile care contin cuvantul imprumut. Cred ca e antrenat mai mult pe texte in engleza, iar regulamentul e in romana.
* Unde este implementata in aplicatie: modelul si prefixele sunt in appsettings.json, la sectiunea Embeddings, si se citesc in Rag/EmbeddingSettings.cs. Rag/DocumentIndex.cs pune prefixul de fragment la indexare si prefixul de intrebare la cautare, deci si tool-ul MCP search_documents foloseste C2. Pagina Administrare (Controllers/AdminController.cs, Views/Admin/Index.cshtml) are sectiunea "Indexul de documente", cu modelul de embeddings, dimensiunea vectorilor (768), prefixele, impartirea pe sectiuni, numarul de fragmente si de carti.

## 4. Folosirea AI

* Instrumente folosite: Claude Code
* La ce pasi: la intrebari generale despre proiect
