class Solution {
public:
    string shortestSuperstring(string s1, string s2) {
        auto ret1 = shortestSuperstring_(s1, s2);
        auto ret2 = shortestSuperstring_(s2, s1);
        return ret1.size() > ret2.size() ? ret2 : ret1;
    }

    string shortestSuperstring_(string s1, string s2) {        
        auto it1 = s1.begin();
        auto it2 = s2.begin();
        while (it1 != s1.end() && it2 != s2.end()) {
            if (*it1 != *it2) {
                it2 = s2.begin();
            } 
            if (*it1 == *it2) {
                ++it2;
            }
            ++it1;
        }        
        std::string ret{};
        ret.reserve(s1.size() + std::distance(it2, s2.end()));
        ret.append(s1.begin(), s1.end());
        ret.append(it2, s2.end());
        return ret;
    }
};