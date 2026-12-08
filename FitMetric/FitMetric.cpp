#include "FitMetric.h"
#include <cmath>

// Выносім канстанты ў ананімны namespace, каб яны былі даступныя ўсім функцыям у гэтым файле
namespace {
    const double MF1 = 495.0;
    const double MF2 = 450.0;
    const double M1 = 1.0324;
    const double M2 = 0.19077; 
    const double M3 = 0.15456;
    const double F1 = 1.29579;
    const double F2 = 0.35004;
    const double F3 = 0.22100;
}

double FatPercentMale(double height, double neck, double waist) {
    // Абарона ад адмоўнага або нулявога значэння пад лагарыфмам
    if (height <= 0.0 || (waist - neck) <= 0.0) {
        return -1.0; // Код памылкі для C#
    }

    return MF1 / (M1 - M2 * std::log10(waist - neck) + M3 * std::log10(height)) - MF2;
}

double FatPercentFemale(double height, double neck, double waist, double hip) {
    if (height <= 0.0 || (waist + hip - neck) <= 0.0) {
        return -1.0; // Код памылкі для C#
    }

    return MF1 / (F1 - F2 * std::log10(waist + hip - neck) + F3 * std::log10(height)) - MF2;
}
