from abc import ABC, abstractmethod
from enum import Enum
from typing import final
from typing import sealed

class Color(Enum):
    BLACK = 1
    WHITE  =2 
    GREY = 3
    BROWN = 4
    DARK_BROWN = 5
    BLACK_STRIPES = 6
    WHITE_STRIPES = 7

class Size(Enum):
    SMALL = 1
    MEDIUM = 2
    LARGE = 3
    HUGE = 4



class Animal(ABC):

    def __init__(self,color: Color, size: Size):
        self._color = color
        self._size = size

    @abstractmethod
    def sound(self):
        pass
    
    @abstractmethod
    def eat(self):
        pass
class Mammalia(Animal):

    def __init__(self,color :Color,size: Size,number_Babies:int):
        super().__init__(color,size)
        self._number_Babies = number_Babies
    
    def sound(self):
        return "Mammal Sound"
    def eat(self):
        return "Mammal Eating"
    
    def run(self):
        return "Running"
@sealed #1.2 sealed class Dog
class Dog(Mammalia):

    def __init__(self,color: Color,size: Size,number_Babies: int,fiece: bool):
        super().__init__(color,size,number_Babies)
        self._fiece = fiece

    def sound(self):
        return "Bark"
    
    def eat(self):
        return "Dog is eating dog food"
    
    def bite(self):
        return "Dog is biting"
    
class thaiRedgeBack(Dog):

    def __init__(self,color: Color,size: Size,number_Babies: int,fiece: bool,origin: str):
        super().__init__(color,size,number_Babies,fiece)
        self._origin = origin

class Aves(Animal):

    def __init__(self,color:Color,size:Size):
        super().__init__(color,size)
    
    def sound(self):
        return "Aves Sound"
    
    def eat(self):
        return "Aves Eating"
    
    def fly(self):
        return "Flying"

class Brid(Aves):

    def __init__(self,color:Color,size:Size,egg:str):
        super().__init__(color,size)
        self._egg = egg

    def sound(self):
        return "Chirp"
    
    def eat(self):
        return "Bird is eating seeds"
@final #1.3 final class HummanningBird
class HummanningBird(Brid):

    def __init__(self,color:Color,size:Size,egg:str):
        super().__init__(color,size,egg)

    def sound(self):
        return "Hello"
    def eat(self):
        return "hummaning eat"
        
class Osteichthyes(Animal):

    def __init__(self,color:Color,size:Size):
        super().__init__(color,size)
        

    def sound(self):
        return "Fish Sound"
    
    def eat(self):
        return "Fish Eating"
    
    def swimming(self):
        return "Swimming"
class Fish(Osteichthyes):

    def __init__(self,color:Color,size:Size,waterGroup:str):
        super().__init__(color,size)
        self._waterGroup = waterGroup

    def sound(self):
        return "Blub"
    def eat(self):
        return "Fish is eating flakes"
    
class AngelFish(Fish):

    def __init__(self,color:Color,size:Size,waterGroup:str,location:str):
        super().__init__(color,size,waterGroup)
        self._location = location

    def sound(self):
        return "Angel Fish Sound"
    def eat(self):
        return "Angel Fish is eating small insects"