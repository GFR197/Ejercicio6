#include <iostream>
using namespace std;

int main() {
    int Matriz[3][3] = {
        {1, 3, 4},
        {9, 6, 7},
        {5, 8, 2}
    };  
 cout << "El recorrido del arreglo por RENGLONES es:" << endl;
 for(int R = 0; R < 3; R++){
    for(int C =  0; C < 3; C++){
        cout << Matriz[R][C] << " ";

    }

 }
 cout << endl;
 cout << "El recorrido del arreglo por COLUMNAS es:" << endl;
  for(int C = 0; C < 3; C++){
    for(int R =  0; R < 3; R++){
        cout << Matriz[R][C] << " ";
 }

}
  return 0;
}