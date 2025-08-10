//*****************************************************************************
//** 869. Reordered Power of 2                                     leetcode  **
//*****************************************************************************

bool reorderedPowerOf2(int n)
{
    int hashbrown[10] = {0};

    int x = n;
    while (x > 0)
    {
        ++hashbrown[x % 10];
        x /= 10;
    }

    for (int i = 0; i < 31; i++)
    {
        int p = 1 << i;

        int pf[10] = {0};
        int t = p;
        while (t > 0)
        {
            ++pf[t % 10];
            t /= 10;
        }

        if (memcmp(hashbrown, pf, sizeof(hashbrown)) == 0)
        {
            return true;
        }
    }

    return false;
}