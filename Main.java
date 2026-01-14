public class Main{
    public static void main(String[] args){


    }
}

enum Color{
    BLACK,WHITE,GREY,BROWN,DARK_BROWN,BLACK_STRIPES,WHITE_STRIPES
}
enum Size{
    SMALL,MEDIUM,LARGE,HUGE
}


abstract class Animal{
    protected Color color;
    protected Size size;

    public Animal(Color color,Size size){
        this.color = color;
        this.size = size;
    }
    public abstract void sound();
    public abstract void eat();



}
class Mammalia extends Animal{
    protected  int number_Babies;
    public Mammalia(Color color ,Size size,int number_Babies){
        super(color, size);
        this.number_Babies = number_Babies;
    }
    public void run(){
        System.out.println("run");
    }
    @Override
    public void sound() {
        System.out.println("mama");
    }

    @Override
    public void eat() {
        System.out.println("eat mama");
    }
}
sealed class Dog extends Mammalia permits ThiaRidgeBack{

    protected  boolean fierce;
    public Dog(Color color, Size size, int number_Babies,boolean fierce) {
        super(color, size, number_Babies);
        this.fierce = fierce;
    }
    public void bark(){
        System.out.println("hong!!");
    }
    public void bite(){
        System.out.println("help");
    }
}
non-sealed class ThiaRidgeBack extends Dog{
    protected  String origin;

    public ThiaRidgeBack(Color color, Size size, int number_Babies, boolean fierce,String origin) {
        super(color, size, number_Babies, fierce);
        this.origin = origin;
    }
}
class Aves extends Animal{


    public Aves(Color color, Size size) {
        super(color, size);
    }

    @Override
    public void sound() {
        System.out.println("grib");
    }

    @Override
    public void eat() {
        System.out.println("eat Aves");
    }
    public void fly(){
        System.out.println("fly");
    }
}
class Bird extends Aves{

    protected  String egg;
    public Bird(Color color, Size size,String egg) {
        super(color, size);
        this.egg = egg;
    }

}
final class HummingBird extends Bird{


    public HummingBird(Color color, Size size, String egg) {
        super(color, size, egg);
    }

}
class Osteicthyes extends Animal{


    public Osteicthyes(Color color, Size size) {
        super(color, size);
    }
    public void swimming(){
        System.out.println("tammm");
    }
    @Override
    public void sound() {
        System.out.println("??");
    }

    @Override
    public void eat() {
        System.out.println("unknown");
    }
}
class Fish extends  Osteicthyes{

    protected  String waterGroup;
    public Fish(Color color, Size size,String waterGroup) {
        super(color, size);
        this.waterGroup = waterGroup;
    }
}
class AngelFish extends Fish{

    protected  String location;
    public AngelFish(Color color, Size size, String waterGroup,String location) {
        super(color, size, waterGroup);
        this.location = location;
    }
}