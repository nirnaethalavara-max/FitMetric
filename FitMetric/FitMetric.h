#pragma once

#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif

extern "C" {
    EXPORT double FatPercentMale(double height, double neck, double waist);
    EXPORT double FatPercentFemale(double height, double neck, double waist, double hip);
}

