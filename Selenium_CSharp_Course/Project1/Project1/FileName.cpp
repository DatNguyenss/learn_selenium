#include <iostream>
#include <vector>
#include <algorithm>
#include <random>
#include <string>

using namespace std;

char table6[6][6];

string normalize(string s)
{
    string res = "";
    for (char c : s)
    {
        if (c != ' ')
        {
            if (c >= 'A' && c <= 'Z')
                c = c - 'A' + 'a';

            res += c;
        }
    }
    return res;
}

void generateTable()
{
    vector<char> pool;

    for (char c = 'a'; c <= 'z'; c++)
        pool.push_back(c);

    for (char c = '0'; c <= '9'; c++)
        pool.push_back(c);

    random_device rd;
    mt19937 g(rd());
    shuffle(pool.begin(), pool.end(), g);

    int k = 0;

    for (int i = 0; i < 6; i++)
        for (int j = 0; j < 6; j++)
            table6[i][j] = pool[k++];
}

pair<int, int> findPos(char c)
{
    for (int i = 0; i < 6; i++)
        for (int j = 0; j < 6; j++)
            if (table6[i][j] == c)
                return { i,j };

    return { -1,-1 };
}

string encrypt6X(string plain, string title)
{
    string res = "";

    for (char c : plain)
    {
        auto pos = findPos(c);

        res += title[pos.first];
        res += title[pos.second];
    }

    return res;
}

string decrypt6X(string text, string title)
{
    string plain = "";

    for (int i = 0; i < text.length(); i += 2)
    {
        int r = -1, c = -1;

        for (int j = 0; j < 6; j++)
        {
            if (title[j] == text[i]) r = j;
            if (title[j] == text[i + 1]) c = j;
        }

        plain += table6[r][c];
    }

    return plain;
}

string columnarEncrypt(string text, string key)
{
    int col = key.length();
    int row = (text.length() + col - 1) / col;

    vector<vector<char>> grid(row, vector<char>(col, 'X'));

    int k = 0;

    for (int i = 0; i < row; i++)
        for (int j = 0; j < col; j++)
            if (k < text.length())
                grid[i][j] = text[k++];

    vector<pair<char, int>> order;

    for (int i = 0; i < col; i++)
        order.push_back({ key[i],i });

    sort(order.begin(), order.end());

    string cipher = "";

    for (auto p : order)
    {
        int c = p.second;

        for (int r = 0; r < row; r++)
            cipher += grid[r][c];
    }

    return cipher;
}

string columnarDecrypt(string cipher, string key)
{
    int col = key.length();
    int row = cipher.length() / col;

    vector<vector<char>> grid(row, vector<char>(col));

    vector<pair<char, int>> order;

    for (int i = 0; i < col; i++)
        order.push_back({ key[i],i });

    sort(order.begin(), order.end());

    int k = 0;

    for (auto p : order)
    {
        int c = p.second;

        for (int r = 0; r < row; r++)
            grid[r][c] = cipher[k++];
    }

    string text = "";

    for (int i = 0; i < row; i++)
        for (int j = 0; j < col; j++)
            text += grid[i][j];

    return text;
}

/*========================
  VIGENERE
========================*/

string encryptV(string ps, string key)
{
    string res = "";
    int k = 0;

    for (int i = 0; i < ps.length(); i++)
    {
        if (ps[i] == ' ')
        {
            res += ' ';
            continue;
        }

        int p = ps[i] - 'a';
        int keyChar = key[k % key.length()] - 'a';

        char c = (p + keyChar) % 26 + 'A';

        res += c;
        k++;
    }

    return res;
}

string decryptV(string cs, string key)
{
    string res = "";
    int k = 0;

    for (int i = 0; i < cs.length(); i++)
    {
        if (cs[i] == ' ')
        {
            res += ' ';
            continue;
        }

        int c = cs[i] - 'A';
        int keyChar = key[k % key.length()] - 'a';

        char p = (c - keyChar + 26) % 26 + 'a';

        res += p;
        k++;
    }

    return res;
}

/*========================
        MAIN
========================*/

int main()
{
    cout << "===== Assignment 1 : Vigenere =====\n";

    string ps = "hello world";
    string key = "abcd";

    string cs = encryptV(ps, key);
    cout << "Cipher: " << cs << endl;

    string res = decryptV(cs, key);
    cout << "Decrypt: " << res << endl;


    cout << "\n===== Assignment 2 : 6x6 Crypto =====\n";

    string keyword = "MARK";
    string title = "HCMUNS";

    generateTable();

    string plaintext = "attack at 10 pm";

    plaintext = normalize(plaintext);

    string ciphertexts = encrypt6X(plaintext, title);

    ciphertexts = columnarEncrypt(ciphertexts, keyword);

    cout << "Results: " << ciphertexts << endl;

    string decryptedtexts = columnarDecrypt(ciphertexts, keyword);
    
    decryptedtexts = decrypt6X(decryptedtexts, title);

    cout << "Results: " << decryptedtexts << endl;

    return 0;
}