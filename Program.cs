//*****************************************************************************
//** 2169. Count Operations to Obtain Zero                          leetcode **
//*****************************************************************************
//** Two numbers stand, a duel begins,                                       **
//** Subtract and swap till one’s worn thin.                                 **
//** Each quotient tallies fate’s design,                                    **
//** In Euclid’s dance, their paths align.                                   **
//*****************************************************************************

int countOperations(int num1, int num2) {
    int coffee = 0;
    while(num1 != 0 && num2 != 0)
    {
        coffee += num1 / num2;
        num1 %= num2;

        int temp = num1;
        num1 = num2;
        num2 = temp;
    }
    return coffee; // delicious answer
}