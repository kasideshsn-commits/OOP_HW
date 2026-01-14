
#include <iostream>
using namespace std;

enum class Color{
   BLACK, WHITE,GREY, BROWN,DARK_BROWN,BLACK_STRIPES,WHITE_STRIPES 
};
enum class Size{
   SMALL, MEDIUM, LARGE , HUGE
};

class Animal{
    protected :
        Color color;
        Size size;
    public:
    Animal(Color color ,Size size){
        this->color = color;
        this->size = size;
    }
    virtual void sound() = 0;
    virtual void eat()=0;

};
class Mammalia : public Animal{
    protected:
    int number_Babies;
    public:
    Mammalia(Color color ,Size size,int number_Babies):Animal(color,size),number_Babies(number_Babies){}
    void sound() override{ cout<<"Mammal Sound"<<endl; }
    void eat() override{cout << "Mammal Eating"<<endl;}



}